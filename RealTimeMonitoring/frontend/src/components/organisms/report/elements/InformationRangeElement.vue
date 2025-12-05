<template>
  <div class="info-range-wrapper">
    <!-- Shield for editing mode -->
    <div v-if="isEditing" class="click-shield" @dblclick="openDropdown"></div>

    <!-- MAIN DISPLAY AREA -->
    <div
      class="info-display"
      :style="{
        fontSize: localFontSize + 'px',
        textAlign: localAlign,
        justifyContent: alignmentMap[localAlign],
      }"
    >
      {{ displayText }}
    </div>

    <!-- CONFIG DROPDOWN -->
    <el-dropdown
      v-if="isDropdownOpen"
      ref="dropdown"
      class="drag-ignore"
      trigger="contextmenu"
      placement="bottom-start"
      :hide-on-click="false"
      style="width: 100%; height: 100%"
      @visible-change="onDropdownToggle"
    >
      <!-- dummy trigger -->
      <div class="dropdown-anchor"></div>

      <template #dropdown>
        <el-dropdown-menu class="drag-ignore" style="width: 300px">
          <!-- FORMAT TYPE -->
          <div class="drop-section">
            <strong>Format</strong>
            <el-select
              v-model="localFormat"
              size="small"
              style="width: 277px"
              :teleported="false"
            >
              <el-option
                v-for="fmt in formatOptions"
                :key="fmt.value"
                :label="fmt.label"
                :value="fmt.value"
              />
            </el-select>
          </div>

          <!-- FONT SIZE -->
          <div class="drop-section">
            <strong>Font Size</strong>
            <el-select
              v-model="localFontSize"
              size="small"
              style="width: 277px"
              :teleported="true"
            >
              <el-option
                v-for="s in fontSizes"
                :key="s"
                :label="s + 'px'"
                :value="s"
              />
            </el-select>
          </div>

          <!-- TEXT ALIGN -->
          <div class="drop-section">
            <strong>Text Align</strong>
            <el-button-group class="fmt-group">
              <el-button
                size="small"
                :type="localAlign === 'left' ? 'primary' : ''"
                @click="
                  () => {
                    localAlign = 'left';
                  }
                "
              >
                <span class="material-symbols-rounded text-icon">
                  format_align_left
                </span>
              </el-button>

              <el-button
                size="small"
                :type="localAlign === 'center' ? 'primary' : ''"
                @click="
                  () => {
                    localAlign = 'center';
                  }
                "
              >
                <span class="material-symbols-rounded text-icon">
                  format_align_center
                </span>
              </el-button>

              <el-button
                size="small"
                :type="localAlign === 'right' ? 'primary' : ''"
                @click="
                  () => {
                    localAlign = 'right';
                  }
                "
              >
                <span class="material-symbols-rounded text-icon">
                  format_align_right
                </span>
              </el-button>
            </el-button-group>
          </div>

          <!-- LABEL TEXT -->
          <div class="drop-section">
            <strong>Label Text</strong>
            <el-input
              v-model="localLabel"
              size="small"
              style="width: 277px"
              placeholder="e.g., Report Period"
            />
          </div>
        </el-dropdown-menu>
      </template>
    </el-dropdown>
  </div>
</template>

<script>
import {
  ElDropdown,
  ElDropdownMenu,
  ElSelect,
  ElOption,
  ElInput,
} from 'element-plus';

export default {
  components: {
    ElDropdown,
    ElDropdownMenu,
    ElSelect,
    ElOption,
    ElInput,
  },
  props: {
    element: { type: Object, required: true },
    isEditing: Boolean,
    dateRange: {
      type: Object,
      default: () => ({
        start: new Date(2025, 0, 1),
        end: new Date(2025, 11, 31),
      }),
    },
  },
  emits: ['update:config'],
  data() {
    return {
      isDropdownOpen: false,
      localFormat: this.element.config.format ?? 'full',
      localFontSize: this.element.config.fontSize ?? 14,
      localAlign: this.element.config.align ?? 'left',
      localLabel: this.element.config.label ?? 'Report Period',

      fontSizes: [10, 12, 14, 16, 18, 20, 24, 30, 36, 48, 60],
      formatOptions: [
        { label: 'Full (DD/MM/YYYY HH:mm)', value: 'full' },
        { label: 'Date Only (DD/MM/YYYY)', value: 'date' },
        { label: 'Short (DD MMM YYYY)', value: 'short' },
        { label: 'Long (DD MMMM YYYY)', value: 'long' },
      ],
      alignOptions: [
        { label: 'Left', value: 'left' },
        { label: 'Center', value: 'center' },
        { label: 'Right', value: 'right' },
      ],
    };
  },
  computed: {
    displayText() {
      const start = this.dateRange.start;
      const end = this.dateRange.end;
      const label = this.localLabel ? `${this.localLabel}: ` : '';

      return `${label}${this.formatDate(start)} - ${this.formatDate(end)}`;
    },
    alignmentMap() {
      return {
        left: 'flex-start',
        center: 'center',
        right: 'flex-end',
      };
    },
  },
  methods: {
    openDropdown() {
      this.isDropdownOpen = true;
      this.$nextTick(() => {
        this.$refs.dropdown?.handleOpen();
      });
    },
    onDropdownToggle(open) {
      if (!open) {
        this.saveConfig();
      }
    },
    saveConfig() {
      this.isDropdownOpen = false;
      this.$emit('update:config', {
        format: this.localFormat,
        fontSize: this.localFontSize,
        align: this.localAlign,
        label: this.localLabel,
      });
    },
    formatDate(date) {
      if (!(date instanceof Date)) {
        date = new Date(date);
      }

      const day = String(date.getDate()).padStart(2, '0');
      const month = String(date.getMonth() + 1).padStart(2, '0');
      const year = date.getFullYear();
      const hours = String(date.getHours()).padStart(2, '0');
      const minutes = String(date.getMinutes()).padStart(2, '0');

      const monthNames = [
        'January',
        'February',
        'March',
        'April',
        'May',
        'June',
        'July',
        'August',
        'September',
        'October',
        'November',
        'December',
      ];
      const monthNamesShort = [
        'Jan',
        'Feb',
        'Mar',
        'Apr',
        'May',
        'Jun',
        'Jul',
        'Aug',
        'Sep',
        'Oct',
        'Nov',
        'Dec',
      ];

      switch (this.localFormat) {
        case 'full':
          return `${day}/${month}/${year} ${hours}:${minutes}`;
        case 'date':
          return `${day}/${month}/${year}`;
        case 'short':
          return `${day} ${monthNamesShort[date.getMonth()]} ${year}`;
        case 'long':
          return `${day} ${monthNames[date.getMonth()]} ${year}`;
        default:
          return `${day}/${month}/${year}`;
      }
    },
  },
};
</script>

<style scoped>
.info-range-wrapper {
  width: 100%;
  height: 100%;
  position: relative;
}

.click-shield {
  position: absolute;
  inset: 0;
  z-index: 10;
  background: transparent;
}

.info-display {
  width: 100%;
  height: 100%;
  padding: 8px;
  display: flex;
  align-items: center;
  font-weight: 500;
  color: #333;
  white-space: pre-wrap;
  overflow-wrap: break-word;
}

.dropdown-anchor {
  position: absolute;
}

/* Dropdown content */
.drop-section {
  width: 220px;
  display: flex;
  flex-direction: column;
  padding: 12px 12px;
}

.radio-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
  margin-top: 8px;
}

.radio-group label {
  display: flex;
  align-items: center;
  gap: 6px;
  cursor: pointer;
}
</style>
