<template>
  <div class="summary-wrapper">
    <!-- Shield: editing mode -->
    <div v-if="isEditing" class="click-shield" @dblclick="openDropdown"></div>

    <!-- MAIN PREVIEW PIE CHART -->
    <div class="chart-box">
      <v-chart :option="chartOption" autoresize />
    </div>

    <!-- CONFIG DROPDOWN -->
    <el-dropdown
      v-if="isDropdownOpen"
      ref="dropdown"
      class="drag-ignore"
      trigger="contextmenu"
      placement="bottom-start"
      style="width: 100%; height: 100%"
      @visible-change="onDropdownToggle"
    >
      <!-- dummy anchor -->
      <div class="dropdown-anchor"></div>

      <template #dropdown>
        <el-dropdown-menu class="drag-ignore">
          <!-- COLOR SETTINGS -->
          <div class="drop-section">
            <strong>Critical High</strong>
            <input v-model="colors.CriticalHigh" type="color" />
          </div>

          <div class="drop-section">
            <strong>Critical Low</strong>
            <input v-model="colors.CriticalLow" type="color" />
          </div>

          <div class="drop-section">
            <strong>Normal</strong>
            <input v-model="colors.Normal" type="color" />
          </div>

          <div class="drop-section">
            <strong>Anomaly</strong>
            <input v-model="colors.Anomaly" type="color" />
          </div>
        </el-dropdown-menu>
      </template>
    </el-dropdown>
  </div>
</template>

<script>
import { ElDropdown, ElDropdownMenu } from 'element-plus';
import { use } from 'echarts/core';
import { CanvasRenderer } from 'echarts/renderers';
import { PieChart } from 'echarts/charts';
import { TooltipComponent, LegendComponent } from 'echarts/components';
import VChart from 'vue-echarts';

use([CanvasRenderer, PieChart, TooltipComponent, LegendComponent]);

export default {
  components: { ElDropdown, ElDropdownMenu, VChart },
  props: {
    element: { type: Object, required: true },
    isEditing: Boolean,
  },
  emits: ['update:config'],
  data() {
    return {
      isDropdownOpen: false,
      colors: {
        CriticalHigh: this.element.config?.colors?.CriticalHigh ?? '#ef4444',
        CriticalLow: this.element.config?.colors?.CriticalLow ?? '#3b82f6',
        Normal: this.element.config?.colors?.Normal ?? '#22c55e',
        Anomaly: this.element.config?.colors?.Anomaly ?? '#a855f7',
      },
    };
  },
  computed: {
    chartOption() {
      return {
        animation: false,
        tooltip: { trigger: 'item' },
        legend: { top: 0, left: 'center' },
        series: [
          {
            type: 'pie',
            radius: '60%',
            label: {
              formatter: ({ name, value, percent }) => {
                return `${name}\n${percent}%\n(${value})`;
              },
              fontSize: 12,
            },
            data: [
              {
                name: 'Critical High',
                value: 3,
                itemStyle: { color: this.colors.CriticalHigh },
              },
              {
                name: 'Critical Low',
                value: 2,
                itemStyle: { color: this.colors.CriticalLow },
              },
              {
                name: 'Normal',
                value: 12,
                itemStyle: { color: this.colors.Normal },
              },
              {
                name: 'Anomaly',
                value: 4,
                itemStyle: { color: this.colors.Anomaly },
              },
            ],
          },
        ],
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
      if (!open) this.saveConfig();
    },
    saveConfig() {
      this.isDropdownOpen = false;
      this.$emit('update:config', {
        colors: {
          CriticalHigh: this.colors.CriticalHigh,
          CriticalLow: this.colors.CriticalLow,
          Normal: this.colors.Normal,
          Anomaly: this.colors.Anomaly,
        },
      });
    },
  },
};
</script>

<style scoped>
.summary-wrapper {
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

.chart-box {
  width: 100%;
  height: 100%;
}

.dropdown-anchor {
  position: absolute;
}

.drop-section {
  width: 200px;
  padding: 3px 10px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}
</style>
