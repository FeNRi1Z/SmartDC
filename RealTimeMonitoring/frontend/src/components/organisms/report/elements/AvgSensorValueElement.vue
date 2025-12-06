<template>
  <div class="avg-wrapper">
    <div v-if="isEditing" class="click-shield" @dblclick="openDropdown"></div>
    <!-- Dropdown Trigger -->
    <el-dropdown
      ref="dropdown"
      style="width: 100%; height: 100%"
      trigger="contextmenu"
      @visible-change="onDropdownToggle"
    >
      <!-- PREVIEW BOX (เป็นตัว trigger) -->
      <div class="preview-box">
        <div class="title">Avg {{ localSensor }} Value</div>
        <div class="value">
          12.34 <span v-if="localShowUnit"> {{ unit }}</span>
        </div>
      </div>

      <!-- DROPDOWN MENU -->
      <template #dropdown>
        <el-dropdown-menu>
          <div class="drop-section">
            <div>
              <strong>Sensor Type</strong>
              <div class="radio-group">
                <label
                  ><input v-model="localSensor" type="radio" value="Temp." />
                  Temp.</label
                >
                <label
                  ><input v-model="localSensor" type="radio" value="Humid." />
                  Humid.</label
                >
                <label
                  ><input v-model="localSensor" type="radio" value="Power" />
                  Power</label
                >
              </div>
            </div>

            <div style="display: flex; gap: 1rem">
              <strong>Show Unit</strong>
              <input v-model="localShowUnit" type="checkbox" />
            </div>
          </div>
        </el-dropdown-menu>
      </template>
    </el-dropdown>
  </div>
</template>

<script>
import { ElDropdown, ElDropdownMenu } from 'element-plus';

export default {
  components: { ElDropdown, ElDropdownMenu },
  props: {
    element: { type: Object, required: true },
    isEditing: Boolean,
  },
  emits: ['update:config'],

  data() {
    return {
      localSensor: this.element.config.sensorType ?? 'Temp.',
      localShowUnit: this.element.config.showUnit ?? true,
    };
  },

  computed: {
    unit() {
      switch (this.localSensor) {
        case 'Temp.':
          return '°C';
        case 'Humid.':
          return '%RH';
        case 'Power':
          return 'W.';
        default:
          return '';
      }
    },
  },

  methods: {
    /** เปิด dropdown ด้วย double-click */
    openDropdown() {
      this.$refs.dropdown.handleOpen();
    },
    closeDropdown() {
      this.$refs.dropdown.handleClose();
    },
    /** เมื่อ dropdown เปิด/ปิด */
    onDropdownToggle(state) {
      if (!state) {
        this.saveConfig();
      }
    },
    saveConfig() {
      this.$emit('update:config', {
        sensorType: this.localSensor,
        showUnit: this.localShowUnit,
      });
    },
  },
};
</script>

<style scoped>
.avg-wrapper {
  display: flex;
  width: 100%;
  height: 100%;
  position: relative;
  overflow: hidden; /* ตัดส่วนเกินทิ้ง */
}

.click-shield {
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 10; /* อยู่บนสุดใน element นี้ */
  /* สีใส แต่มีตัวตนให้คลิกโดน */
  background: transparent;
}

/* PREVIEW */
.preview-box {
  width: 100%;
  height: 100%;
  padding: 8px;
  background: transparent;

  /* FIX 2: เปลี่ยนการจัดวางเป็น Flexbox เพื่อให้ Content อยู่ตรงกลางเสมอเมื่อ Resize */
  display: flex;
  flex-direction: column;
  justify-content: center; /* จัดกึ่งกลางแนวตั้ง */
  align-items: center; /* จัดกึ่งกลางแนวนอน */

  cursor: pointer;
  user-select: none;
}

.title {
  color: black;
  font-size: 14px;
  font-weight: 600;
}

.value {
  color: black;
  font-size: 22px;
  font-weight: 700;
  margin-top: 6px;
}

/* Dropdown content styling */
.drop-section {
  display: flex;
  flex-direction: column;
  width: 100%;
  padding: 0 20px;
}

.radio-group {
  display: flex;
  flex-direction: column;
  gap: 3px;
}
</style>
