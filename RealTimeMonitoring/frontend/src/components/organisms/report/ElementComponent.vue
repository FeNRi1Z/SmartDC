<template>
  <div
    ref="el"
    class="element-wrapper"
    :class="{
      selected: isSelected,
      interacting: isInteracting,
    }"
    :style="wrapperStyle"
    @mousedown.stop="onWrapperMouseDown"
  >
    <div v-if="isEditing && isSelected" class="drag-handle">
      <span class="material-symbols-rounded">drag_pan</span>
    </div>

    <button
      v-if="isEditing && isSelected && !isInteracting"
      class="delete-btn"
      @click.stop="deleteMe"
      @mousedown.stop
    >
      ✕
    </button>

    <component
      :is="rendererComponent"
      ref="rendererRef"
      :element="local"
      :is-editing="isEditing"
      @update:content="updateContent"
      @update:font-size="updateFontSize"
      @update:align="updateAlign"
      @update:config="updateConfig"
    />
  </div>
</template>

<script>
import interact from 'interactjs';
import TextElement from './elements/TextElement.vue';
import AvgSensorValueElement from './elements/AvgSensorValueElement.vue';
import SensorMinMaxElement from './elements/SensorMinMaxElement.vue';
import EventSummaryElement from './elements/EventSummaryElement.vue';
import InformationRangeElement from './elements/InformationRangeElement.vue';

const GRID = 15;

export default {
  props: {
    isEditing: Boolean,
    element: { type: Object, required: true },
    allElements: { type: Array, required: true },
    selectedId: {
      type: [String, Number, null],
      default: null,
    },
  },
  emits: ['update-element', 'moving', 'delete-element', 'select'],
  data() {
    return {
      local: { ...this.element },
      x: this.element.x,
      y: this.element.y,
      w: this.element.width,
      h: this.element.height,
      interactRef: null,
      isInteracting: false, // ใช้เช็คว่ากำลังลากหรือไม่
      toolbarPos: { top: 0, left: 0 }, // Add this to store position
      animationFrameId: null,
    };
  },
  computed: {
    isSelected() {
      return this.selectedId === this.local.id;
    },
    wrapperStyle() {
      return {
        position: 'absolute',
        left: this.x + 'px',
        top: this.y + 'px',
        width: this.w + 'px',
        height: this.h + 'px',
        zIndex: this.isSelected || this.isInteracting ? 100 : 1,
        touchAction: 'none',
      };
    },
    rendererComponent() {
      switch (this.local.type) {
        case 'text':
          return TextElement;
        case 'avg-sensor':
          return AvgSensorValueElement;
        case 'minmax-sensor':
          return SensorMinMaxElement;
        case 'event-summary':
          return EventSummaryElement;
        case 'information-range':
          return InformationRangeElement;

        default:
          return TextElement;
      }
    },
  },
  watch: {
    element: {
      deep: true,
      handler(newVal) {
        if (!this.isInteracting) {
          this.local = { ...newVal };
          this.x = newVal.x;
          this.y = newVal.y;
          this.w = newVal.width;
          this.h = newVal.height;
        }
      },
    },
    isEditing() {
      this.updateInteractState();
    },
  },
  mounted() {
    this.initInteract();
  },
  beforeUnmount() {
    if (this.$refs.el) interact(this.$refs.el).unset();
  },
  methods: {
    updateInteractState() {
      if (!this.interactRef) return;
      const enabled = this.isEditing;
      this.interactRef.draggable({ enabled: enabled });
      this.interactRef.resizable({ enabled: enabled });
    },
    onWrapperMouseDown() {
      // 1. คลิกปุ๊บ สั่ง Select ทันที (เพื่อให้ขึ้นกรอบฟ้า)
      if (this.isEditing) {
        this.$emit('select', this.local.id);
      }
    },
    triggerChildClose() {
      // เช็คว่า component ลูกมีฟังก์ชัน closeDropdown ให้เรียกไหม
      if (
        this.$refs.rendererRef &&
        typeof this.$refs.rendererRef.closeDropdown === 'function'
      ) {
        this.$refs.rendererRef.closeDropdown();
      }
    },
    initInteract() {
      const el = this.$refs.el;
      if (!el) return;

      this.interactRef = interact(el)
        .draggable({
          enabled: this.isEditing,
          ignoreFrom:
            'button, .text-editor, .stop-drag, .el-select, .el-input, .el-dropdown.drag-ignore',
          modifiers: [
            interact.modifiers.snap({
              targets: [interact.snappers.grid({ x: GRID, y: GRID })],
              range: Infinity,
              relativePoints: [{ x: 0, y: 0 }],
            }),
            interact.modifiers.restrictRect({
              restriction: 'parent',
              endOnly: true,
            }),
          ],
          listeners: {
            start: () => {
              this.isInteracting = true;
              this.triggerChildClose();
              console.log('draging');
              this.$emit('select', this.local.id);
            },
            move: (e) => {
              this.x += e.dx;
              this.y += e.dy;
              this.$emit('moving', {
                x: this.x,
                y: this.y,
                width: this.w,
                height: this.h,
              });
            },
            end: () => {
              this.isInteracting = false;
              this.snapPositionOnly();
              this.commit();
              this.$emit('moving', { done: true });
            },
          },
        })
        .resizable({
          enabled: this.isEditing,
          ignoreFrom:
            'button, .text-editor, .stop-drag, .el-select, .el-input, .el-dropdown.drag-ignore',
          edges: { left: true, right: true, top: true, bottom: true },
          modifiers: [
            interact.modifiers.snapSize({
              targets: [interact.snappers.grid({ x: GRID, y: GRID })],
            }),
          ],
          listeners: {
            start: () => {
              this.isInteracting = true;
              this.triggerChildClose();
              console.log('resizing');
              this.$emit('select', this.local.id);
            },
            move: (e) => {
              this.x += e.deltaRect.left;
              this.y += e.deltaRect.top;
              this.w = e.rect.width;
              this.h = e.rect.height;
            },
            end: () => {
              this.isInteracting = false;
              this.snapSizeAndPos();
              this.commit();
            },
          },
        })
        .actionChecker(
          // eslint-disable-next-line no-unused-vars
          (pointer, event, action, interactable, element, interaction) => {
            if (event.target.closest('.drag-handle')) {
              return { name: 'drag' };
            }
            return action;
          },
        );
    },
    snapPositionOnly() {
      this.x = Math.round(this.x / GRID) * GRID;
      this.y = Math.round(this.y / GRID) * GRID;
    },
    snapSizeAndPos() {
      this.x = Math.round(this.x / GRID) * GRID;
      this.y = Math.round(this.y / GRID) * GRID;
      this.w = Math.round(this.w / GRID) * GRID;
      this.h = Math.round(this.h / GRID) * GRID;
    },
    commit() {
      this.local.x = this.x;
      this.local.y = this.y;
      this.local.width = this.w;
      this.local.height = this.h;
      this.$emit('update-element', { ...this.local });
    },
    updateConfig(cfg) {
      this.local.config = { ...cfg };
      this.$emit('update-element', { ...this.local });
    },
    updateContent(html) {
      this.local.config.html = html;
      this.$emit('update-element', { ...this.local });
    },
    updateFontSize(val) {
      this.local.config.fontSize = val;
      this.$emit('update-element', { ...this.local });
    },
    updateAlign(val) {
      this.local.config.align = val;
      this.$emit('update-element', { ...this.local });
    },
    deleteMe() {
      this.$emit('delete-element', this.local.id);
    },
  },
};
</script>

<style scoped>
.element-wrapper {
  box-sizing: border-box;
  position: absolute;
  /* ใช้ outline แทน border แก้ปัญหากระพริบ */
  outline: 1px dashed transparent;
  transition: outline-color 0.1s;
}

/* Hover: แสดงเส้นประ */
.element-wrapper:hover:not(.selected):not(.interacting) {
  outline: 1px dashed #ccc;
  cursor: auto;
}

/* Selected หรือ Dragging: แสดงเส้นทึบสีฟ้า (กรอบฟ้าที่คุณต้องการ) */
.element-wrapper.selected,
.element-wrapper.interacting {
  outline: 2px solid var(--accent-color);
  background: rgba(125, 152, 196, 0.05); /* ไฮไลท์พื้นหลังจางๆ */
}

/* Cursor control */
.element-wrapper.interacting {
  cursor: grabbing;
}
.element-wrapper:not(.interacting) {
  cursor: default;
}

.drag-handle {
  position: absolute;

  /* ย้ายจาก top/left มาเป็น bottom/right */
  bottom: -22px; /* ดันลงมาข้างล่างเท่ากับความสูงของมัน (ให้ออกนอกกรอบ) */
  right: -22px; /* ชิดขวา (ชดเชย border นิดหน่อย) */

  /* ปรับขนาดและหน้าตา */
  height: 20px;
  width: 20px;
  background-color: var(--accent-color);
  color: white;

  display: flex;
  align-items: center;
  justify-content: center;

  /* เปลี่ยนมุมมน: ให้มนด้านล่างแทน เพราะมันห้อยลงมา */
  border-radius: 5px;

  cursor: grab; /* cursor เป็นรูปมือจับ */
  z-index: 500;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1); /* ใส่เงาหน่อยจะได้ดูมีมิติแยกออกมา */
}

.drag-handle:active {
  cursor: grabbing;
}

.drag-handle .material-symbols-rounded {
  font-size: 1rem; /* ไอคอนขนาดพอดีๆ */
  font-weight: bold;
}

/* ปุ่ม Delete */
.delete-btn {
  position: absolute;
  right: -10px;
  top: -10px;
  background: var(--danger-color);
  color: white;
  border: 1.5px solid white;
  border-radius: 50%;
  width: 24px;
  height: 24px;
  font-size: 14px;
  cursor: pointer;
  z-index: 300;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.2);
}
.delete-btn:hover {
  background: red;
  transform: scale(1.05);
}
</style>
