<template>
  <div class="minmax-wrapper">
    <!-- Shield for editing mode -->
    <div v-if="isEditing" class="click-shield" @dblclick="openDropdown"></div>

    <!-- MAIN PREVIEW AREA = ECHART -->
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
      <!-- dummy trigger -->
      <div class="dropdown-anchor"></div>

      <template #dropdown>
        <el-dropdown-menu class="drag-ignore">
          <!-- SENSOR TYPE (radio only) -->
          <div class="drop-section">
            <strong>Sensor Type</strong>
            <div class="radio-group">
              <label v-for="t in allTypes" :key="t">
                <input v-model="localSensorType" type="radio" :value="t" />
                {{ t }}
              </label>
            </div>
          </div>

          <!-- BAR COLOR -->
          <div class="drop-section" style="align-items: center">
            <strong>Bar Color</strong>
            <input v-model="localBarColor" type="color" />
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
import { BarChart } from 'echarts/charts';
import {
  GridComponent,
  TooltipComponent,
  LegendComponent,
} from 'echarts/components';

import VChart from 'vue-echarts';

use([
  CanvasRenderer,
  BarChart,
  GridComponent,
  TooltipComponent,
  LegendComponent,
]);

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
      localSensorType: this.element.config.sensorType ?? 'Temp.',
      localBarColor: this.element.config.barColor ?? '#3b82f6',
      localDecimals: this.element.config.decimals ?? 2,
      // fixed: one type only
      allTypes: ['Temp.', 'Humid.', 'Power'],
    };
  },
  computed: {
    chartOption() {
      const type = this.localSensorType;
      const min = this.mockMin();
      const max = this.mockMax();

      return {
        animation: false,
        tooltip: { trigger: 'axis' },
        legend: { top: 0 },
        grid: { left: 40, right: 20, top: 30, bottom: 30 },
        xAxis: {
          type: 'category',
          data: ['Min', 'Max'],
        },
        yAxis: {
          type: 'value',
          name: this.unit(type), // << หน่วยขึ้นด้านบนแกน y ครั้งเดียว
          nameLocation: 'end', // ให้ไปอยู่ด้านบนสุด
          nameGap: 8, // ระยะห่างจากแกน (ปรับได้)
          axisLabel: {
            formatter: (val) => {
              // แสดงเลขเฉย ๆ ทศนิยมตาม localDecimals
              return Number(val).toFixed(this.localDecimals);
            },
          },
        },
        series: [
          {
            name: type,
            type: 'bar',
            data: [min, max],
            itemStyle: { color: this.localBarColor },
            label: {
              show: true,
              position: 'top',
              formatter: (p) => Number(p.value).toFixed(this.localDecimals),
            },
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
      if (!open) {
        this.saveConfig();
      }
    },
    saveConfig() {
      this.isDropdownOpen = false;
      this.$emit('update:config', {
        sensorType: this.localSensorType,
        decimals: this.localDecimals,
        barColor: this.localBarColor,
      });
    },
    mockMin() {
      return Number((Math.random() * 10).toFixed(this.localDecimals));
    },
    mockMax() {
      return Number((Math.random() * 20 + 30).toFixed(this.localDecimals));
    },
    unit(type) {
      switch (type) {
        case 'Temp.':
          return '°C';
        case 'Humid.':
          return '%RH';
        case 'Power':
          return 'W.';
      }
    },
  },
};
</script>

<style scoped>
.minmax-wrapper {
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

/* Chart */
.chart-box {
  width: 100%;
  height: 100%;
}

.dropdown-anchor {
  position: absolute;
}

/* Dropdown content */
.drop-section {
  width: 170px;
  display: flex;
  justify-content: space-between;
  padding: 10px 12px;
}

.radio-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
</style>
