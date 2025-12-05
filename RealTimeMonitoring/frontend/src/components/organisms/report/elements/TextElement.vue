<template>
  <div class="text-element-wrapper" :class="{ 'typing-mode': isTyping }">
    <!-- SHIELD (อยู่ใน edit mode แต่ยังไม่ได้พิมพ์) -->
    <div
      v-if="isEditing && !isTyping"
      class="click-shield"
      @dblclick="enterTyping"
    ></div>

    <!-- TOOLBAR (แสดงเฉพาะตอน typing mode) -->
    <teleport to="body">
      <div
        v-if="isEditing && isTyping"
        ref="toolbar"
        class="custom-toolbar stop-drag"
        :style="{
          position: 'absolute',
          top: toolbarPos.top + 'px',
          left: toolbarPos.left + 'px',
          zIndex: 9999,
          pointerEvents: 'auto',
        }"
        @mousedown.stop
        @mousemove.stop
        @click.stop
      >
        <el-button-group class="fmt-group">
          <el-button
            size="small"
            :type="currentFormat.bold ? 'primary' : ''"
            @click="exec('bold')"
          >
            <b>B</b>
          </el-button>
          <el-button
            size="small"
            :type="currentFormat.italic ? 'primary' : ''"
            @click="exec('italic')"
          >
            <i>I</i>
          </el-button>
          <el-button
            size="small"
            :type="currentFormat.underline ? 'primary' : ''"
            @click="exec('underline')"
          >
            <u>U</u>
          </el-button>
        </el-button-group>

        <el-select
          v-model="fontSize"
          size="small"
          style="width: 80px; margin: 0 8px"
          @change="updateFont"
        >
          <el-option
            v-for="s in sizes"
            :key="s"
            :label="s + 'px'"
            :value="s"
            @click.stop
          />
        </el-select>

        <el-button-group class="fmt-group">
          <el-button
            size="small"
            :type="element.config.align === 'left' ? 'primary' : ''"
            @click="setAlign('left')"
          >
            <span class="material-symbols-rounded text-icon">
              format_align_left
            </span>
          </el-button>

          <el-button
            size="small"
            :type="element.config.align === 'center' ? 'primary' : ''"
            @click="setAlign('center')"
          >
            <span class="material-symbols-rounded text-icon">
              format_align_center
            </span>
          </el-button>

          <el-button
            size="small"
            :type="element.config.align === 'right' ? 'primary' : ''"
            @click="setAlign('right')"
          >
            <span class="material-symbols-rounded text-icon">
              format_align_right
            </span>
          </el-button>
        </el-button-group>
      </div>
    </teleport>

    <!-- TEXT EDITOR -->
    <div
      ref="editor"
      class="text-editor"
      :contenteditable="isTyping"
      :style="{
        fontSize: fontSize + 'px',
        textAlign: element.config.align,
        cursor: isTyping ? 'text' : 'default',
      }"
      @dblclick="enterTyping"
      @input="onInput"
      @mouseup="updateToolbarState"
      @keyup="updateToolbarState"
      @click="onEditorClick"
    ></div>
  </div>
</template>

<script>
import { ElSelect, ElOption, ElButton, ElButtonGroup } from 'element-plus';

export default {
  components: {
    ElSelect,
    ElOption,
    ElButton,
    ElButtonGroup,
  },

  props: {
    element: { type: Object, required: true },
    isEditing: Boolean,
  },

  emits: ['update:content', 'update:font-size', 'update:align'],

  data() {
    return {
      isTyping: false,
      sizes: [10, 12, 14, 16, 18, 20, 24, 30, 36, 48, 60],
      fontSize: this.element.config.fontSize ?? 14,
      currentFormat: { bold: false, italic: false, underline: false },
      toolbarPos: { top: 0, left: 0 },
      animationFrameId: null,
    };
  },
  computed: {},
  watch: {
    'element.x'() {
      if (this.isTyping) this.updateToolbarPosition();
    },
    'element.y'() {
      if (this.isTyping) this.updateToolbarPosition();
    },
    'element.width'() {
      if (this.isTyping) this.updateToolbarPosition();
    },
    'element.height'() {
      if (this.isTyping) this.updateToolbarPosition();
    },
    isTyping(val) {
      if (val) {
        this.startTracking();
      } else {
        this.stopTracking();
      }
    },
  },
  mounted() {
    this.$refs.editor.innerHTML = this.element.config.html ?? '';
    document.addEventListener('mousedown', this.handleBlurCheck);
    window.addEventListener('resize', this.updateToolbarPosition);
    window.addEventListener('scroll', this.updateToolbarPosition, true);
  },

  beforeUnmount() {
    document.removeEventListener('mousedown', this.handleBlurCheck);
    window.removeEventListener('resize', this.updateToolbarPosition);
    window.removeEventListener('scroll', this.updateToolbarPosition, true);
    this.stopTracking();
  },

  methods: {
    updateToolbarPosition() {
      if (!this.$el) return;
      const rect = this.$el.getBoundingClientRect();
      const toolbarHeight = 50; // Approx height

      this.toolbarPos = {
        top: rect.top + window.scrollY - toolbarHeight,
        left: rect.left + window.scrollX,
      };
    },
    startTracking() {
      const loop = () => {
        this.updateToolbarPosition();
        if (this.isTyping) {
          this.animationFrameId = requestAnimationFrame(loop);
        }
      };
      loop();
    },
    stopTracking() {
      if (this.animationFrameId) {
        cancelAnimationFrame(this.animationFrameId);
        this.animationFrameId = null;
      }
    },
    enterTyping() {
      if (!this.isEditing) return;
      this.isTyping = true;
      // Remove $nextTick logic for focus here, handle it in watcher or keep simple
      this.$nextTick(() => {
        const ed = this.$refs.editor;
        ed.focus();
        this.updateToolbarState();
        this.updateToolbarPosition(); // Initial position update
      });
    },
    /** ออกจาก typing mode ถ้าคลิกนอก element */
    handleBlurCheck(e) {
      if (!this.isTyping) return;

      const clickTarget = e.target;

      // 1. เช็คว่ากดลงใน Editor หรือไม่ (Wrapper เดิม)
      const isEditor = this.$el.contains(clickTarget);

      // 2. เช็คว่ากดลงใน Toolbar หรือไม่ (ต้องมี ref="toolbar")
      const toolbar = this.$refs.toolbar;
      const isToolbar = toolbar && toolbar.contains(clickTarget);

      // 3. [สำคัญ] เช็คว่ากดลงใน Dropdown/Select ของ Element Plus หรือไม่
      // Element Plus จะสร้าง popup ที่มี class .el-popper ที่ body
      const isPopper = clickTarget.closest('.el-popper');

      // ถ้าไม่ได้กดใน 3 พื้นที่นี้เลย ค่อยสั่งปิด
      if (!isEditor && !isToolbar && !isPopper) {
        this.isTyping = false;
      }
    },
    /** เมื่อพิมพ์ */
    onInput() {
      this.$emit('update:content', this.$refs.editor.innerHTML);
      this.updateToolbarState();
      this.updateToolbarPosition();
    },
    /** กดภายใน editor แต่ไม่ใช้ dblclick */
    onEditorClick() {
      if (!this.isEditing) return;
      if (!this.isTyping) return; // ต้อง double-click เพื่อเข้า typing
    },
    /** Format actions */
    exec(cmd) {
      document.execCommand(cmd, false, null);
      this.$refs.editor.focus();
      this.onInput();
    },
    updateFont(val) {
      const size = Number(val);
      this.fontSize = size;
      this.$emit('update:font-size', size);
      this.$refs.editor.focus();
    },
    setAlign(al) {
      this.$emit('update:align', al);
      this.$refs.editor.focus();
    },
    updateToolbarState() {
      this.currentFormat.bold = document.queryCommandState('bold');
      this.currentFormat.italic = document.queryCommandState('italic');
      this.currentFormat.underline = document.queryCommandState('underline');
    },
  },
};
</script>

<style scoped>
.text-element-wrapper {
  width: 100%;
  height: 100%;
  position: relative;
}

.custom-toolbar {
  background: white;
  border: 1px solid #ddd;
  border-radius: 5px;
  padding: 8px;
  display: flex;
  gap: 6px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  cursor: default !important;
  pointer-events: auto; /* ยกเลิก resize หรือ drag จาก interact.js */
}

.text-editor {
  width: 100%;
  height: 100%;
  padding: 6px;
  outline: none;
  white-space: pre-wrap;
  overflow-wrap: break-word;
  overflow: hidden;
}

.click-shield {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 20;
  background: transparent;
}
</style>
