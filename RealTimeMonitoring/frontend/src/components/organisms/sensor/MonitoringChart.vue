<template>
  <div class="monitoring-chart">
    <!-- Header + DateTime Filter -->
    <div v-if="targetSensor.sensor_type !== 'Cam.'" class="chart-header">
      <div class="bucket-selector">
        <el-select
          v-model="chartFilterTemp.bucket"
          size="small"
          @change="onBucketChange"
        >
          <el-option
            v-for="bucket in bucketOptions"
            :key="bucket"
            :label="bucket"
            :value="bucket"
          />
        </el-select>
      </div>

      <div>
        <el-date-picker
          v-if="!isMobile"
          :key="'desk'"
          v-model="chartFilterTemp.dateTimeRange"
          type="datetimerange"
          range-separator="To"
          start-placeholder="Start Date & Time"
          end-placeholder="End Date & Time"
          format="YYYY-MM-DD HH:mm"
          :shortcuts="dateTimeShortcuts"
          :editable="false"
          :teleported="false"
          size="small"
          @change="onDateConfirm"
        />

        <div v-else class="mobile-picker-block">
          <div style="width: 100%; display: flex; gap: 0.5rem">
            <el-date-picker
              v-model="mobileDateTime.startDate"
              type="date"
              placeholder="Start Date"
              size="small"
              style="width: 50%"
            />
            <el-time-picker
              v-model="mobileDateTime.startTime"
              arrow-control
              placeholder="Start time"
              size="small"
              style="width: 50%"
            />
          </div>
          <div style="width: 100%; display: flex; gap: 0.5rem">
            <el-date-picker
              v-model="mobileDateTime.endDate"
              type="date"
              placeholder="End Date"
              size="small"
              style="width: 50%"
            />
            <el-time-picker
              v-model="mobileDateTime.endTime"
              arrow-control
              placeholder="End time"
              size="small"
              style="width: 50%"
            />
          </div>
          <div style="width: 100%; display: flex; justify-content: flex-end">
            <el-button
              color="var(--primary-color)"
              size="small"
              style="width: 15%"
              @click="onMobileConfirm"
            >
              Apply
            </el-button>
          </div>
        </div>
      </div>
    </div>

    <!-- Chart -->
    <VChart
      v-if="targetSensor.sensor_type !== 'Cam.'"
      class="chart-wrapper"
      :option="chartOption"
      autoresize
    />

    <div v-else class="cam-wrapper">
      <video ref="Camera" class="cam-video" autoplay muted></video>
    </div>
  </div>
</template>

<script>
import api from '../../../api/axios';
import { useUiStore } from '../../../store/ui';

import Hls from 'hls.js';

import {
  ElSelect,
  ElOption,
  ElDatePicker,
  ElTimePicker,
  ElButton,
} from 'element-plus';
import { use } from 'echarts/core';
import { CanvasRenderer } from 'echarts/renderers';
import { LineChart } from 'echarts/charts';
import {
  TooltipComponent,
  GridComponent,
  LegendComponent,
  MarkLineComponent,
  DataZoomComponent,
  DataZoomInsideComponent,
  DataZoomSliderComponent,
} from 'echarts/components';
import VChart from 'vue-echarts';
import { mapState } from 'pinia';

use([
  CanvasRenderer,
  LineChart,
  TooltipComponent,
  GridComponent,
  LegendComponent,
  MarkLineComponent,
  DataZoomComponent,
  DataZoomInsideComponent,
  DataZoomSliderComponent,
]);

const baseChartOption = {
  backgroundColor: 'transparent',
  animation: true,
  animationDuration: 1000,
  animationEasing: 'linear',
  tooltip: {
    trigger: 'axis',
  },
  grid: {
    show: true,
    top: '5%',
    bottom: '5%',
    left: '5%',
    right: '8%',
    //  containLabel: true,
    borderColor: '#DCDFE6',
    borderWidth: 1,
  },
  xAxis: { type: 'category', data: [] },
  yAxis: {
    type: 'value',
    scale: true,
    //  min: (v) => v.min - 1,
    //  max: (v) => v.max + 1,
  },
  series: [
    {
      type: 'line',
      smooth: true,
      data: [],
      name: 'Value',
    },
  ],
};

export default {
  name: 'MonitoringChart',

  components: {
    ElSelect,
    ElOption,
    ElDatePicker,
    ElTimePicker,
    ElButton,
    VChart,
  },

  props: {
    targetSensor: { type: Object, required: true },
  },

  data() {
    return {
      dateTimeShortcuts: [
        {
          text: 'Last hour',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setHours(start.getHours() - 1);
            return [start, end];
          },
        },
        {
          text: 'Last day',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setDate(start.getDate() - 1);
            return [start, end];
          },
        },
        {
          text: 'Last week',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setDate(start.getDate() - 7);
            return [start, end];
          },
        },
        {
          text: 'Last month',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setMonth(start.getMonth() - 1);
            return [start, end];
          },
        },
        {
          text: '1 Oct - 7 Oct',
          value: () => {
            const year = new Date().getFullYear();
            const start = new Date(year, 9, 1);
            const end = new Date(year, 9, 7);
            return [start, end];
          },
        },
      ],
      bucketOptions: [
        '1 minute',
        '5 minute',
        '15 minute',
        '30 minute',
        '45 minute',
        '1 hour',
      ],
      chartFilterTemp: {
        dateTimeRange: null,
        bucket: '1 minute',
      },
      mobileDateTime: {
        startDate: null,
        startTime: null,
        endDate: null,
        endTime: null,
      },
      chartData: [], // backend response
      chartOption: {
        ...baseChartOption,
        tooltip: {
          ...baseChartOption.tooltip,
          formatter: (params) => this.tooltipFormatter(params),
        },
      },
      graphColors: {
        'Temp.': '#d62d20',
        'Humid.': '#0057e7',
        Power: '#ffa700',
      },
      camHls: null,
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
  },
  watch: {
    'targetSensor.config': {
      handler() {
        this.updateChartOption();
      },
      deep: true,
    },
  },
  mounted() {
    if (this.targetSensor.sensor_type === 'Cam.') {
      this.$nextTick(() => {
        this.initCameraStream();
      });
    }

    if (!this.chartFilterTemp.dateTimeRange) {
      this.chartFilterTemp.dateTimeRange = null;
    }

    this.updateChartOption();
  },
  beforeUnmount() {
    if (this.hls) {
      this.hls.destroy();
      this.hls = null;
    }
  },
  methods: {
    formatTimeOnly(ts) {
      const d = new Date(ts);
      const pad = (n) => (n < 10 ? '0' + n : n);
      if (Number.isNaN(d.getTime())) return '--:--';
      return `${pad(d.getHours())}:${pad(d.getMinutes())}`;
    },
    formatLocalIso(d) {
      if (!(d instanceof Date) || Number.isNaN(d.getTime())) return null;
      const s = d.toLocaleString('sv-SE');
      return s.replace(' ', 'T');
    },
    findDaySplitLines() {
      const splits = [];

      for (let i = 1; i < this.chartData.length; i++) {
        const prev = new Date(this.chartData[i - 1].timestamp);
        const curr = new Date(this.chartData[i].timestamp);

        const prevDay = prev.getDate();
        const currDay = curr.getDate();

        if (prevDay !== currDay) {
          const label = `${curr.getFullYear()}-${String(curr.getMonth() + 1).padStart(2, '0')}-${String(curr.getDate()).padStart(2, '0')}`;

          splits.push({
            xAxis: i,
            label: {
              formatter: label,
              color: '#999',
              fontSize: 11,
            },
            lineStyle: {
              color: '#bbb',
              type: 'dashed',
            },
          });
        }
      }

      return splits;
    },
    tooltipFormatter(params) {
      const p = params[0];
      const item = this.chartData[p.dataIndex];
      if (!item) return '';

      const d = new Date(item.timestamp);
      const dateStr = `${d.getFullYear()}-${(d.getMonth() + 1)
        .toString()
        .padStart(2, '0')}-${d.getDate().toString().padStart(2, '0')}`;
      const timeStr = `${d.getHours().toString().padStart(2, '0')}:${d
        .getMinutes()
        .toString()
        .padStart(2, '0')}`;

      return `<b>${dateStr} ${timeStr}</b><br/>${p.seriesName}: ${p.data} ${this.targetSensor.data_unit}`;
    },
    updateChartOption() {
      const color =
        this.graphColors[this.targetSensor.sensor_type] || '#909399';

      const cfg = this.targetSensor.config || {};
      const upper = cfg.upper_threshold ?? null;
      const lower = cfg.lower_threshold ?? null;

      const thresholdLines = [];

      if (upper !== null) {
        thresholdLines.push({
          yAxis: upper,
          lineStyle: { color: 'black', type: 'dashed', width: 2 },
          label: {
            formatter: `Upper: ${upper} ${this.targetSensor.data_unit}`,
            color: 'black',
          },
        });
      }

      if (lower !== null) {
        thresholdLines.push({
          yAxis: lower,
          lineStyle: { color: 'black', type: 'dashed', width: 2 },
          label: {
            formatter: `Lower: ${lower} ${this.targetSensor.data_unit}`,
            color: 'black',
          },
        });
      }

      const daySplits = this.findDaySplitLines();

      const xData =
        this.chartData.length > 0
          ? this.chartData.map((d) => this.formatTimeOnly(d.timestamp))
          : [];

      const yData =
        this.chartData.length > 0 ? this.chartData.map((d) => d.value) : [];

      this.chartOption = {
        ...baseChartOption,
        color: [color],
        tooltip: {
          ...baseChartOption.tooltip,
          formatter: (params) => this.tooltipFormatter(params),
        },
        xAxis: {
          ...baseChartOption.xAxis,
          data: xData,
        },
        series: [
          {
            ...baseChartOption.series[0],
            data: yData,
            markLine: {
              symbol: 'none',
              data: [...thresholdLines, ...daySplits],
            },
          },
        ],
      };
    },
    async handleSensorHistory(startDate, endDate, bucket) {
      if (!startDate || !endDate) return;

      const startStr = this.formatLocalIso(startDate);
      const endStr = this.formatLocalIso(endDate);

      if (!startStr || !endStr) return;

      try {
        const res = await api.post(
          `/api/sensors/${this.targetSensor.id}/history`,
          {
            start: startStr,
            end: endStr,
            bucket,
          },
        );
        this.chartData = res.data.data || [];
        this.updateChartOption();
      } catch (err) {
        console.error('Fetch error:', err);
        this.chartData = [];
        this.updateChartOption();
      }
    },
    async onDateConfirm(val) {
      if (!val || val.length !== 2) {
        this.chartFilterTemp.dateTimeRange = null;
        this.chartData = [];
        this.updateChartOption();
        return;
      }
      const [start, end] = val;
      await this.handleSensorHistory(start, end, this.chartFilterTemp.bucket);
    },
    async onBucketChange() {
      const range = this.chartFilterTemp.dateTimeRange;
      if (!range) return;
      await this.handleSensorHistory(
        range[0],
        range[1],
        this.chartFilterTemp.bucket,
      );
    },
    combineMobileDateTime() {
      const { startDate, startTime, endDate, endTime } = this.mobileDateTime;

      if (!startDate || !startTime || !endDate || !endTime) {
        return null; // incomplete input
      }

      const getMergedDate = (dateObj, timeObj) => {
        const d = new Date(dateObj);
        const t = new Date(timeObj);

        d.setHours(t.getHours());
        d.setMinutes(t.getMinutes());
        d.setSeconds(0);
        d.setMilliseconds(0);

        return d;
      };

      const start = getMergedDate(startDate, startTime);
      const end = getMergedDate(endDate, endTime);

      return [start, end];
    },
    async onMobileConfirm() {
      const range = this.combineMobileDateTime();
      if (!range) {
        return;
      }

      this.chartFilterTemp.dateTimeRange = range;

      const [start, end] = range;

      await this.handleSensorHistory(start, end, this.chartFilterTemp.bucket);
    },
    initCameraStream() {
      if (this.targetSensor.sensor_type !== 'Cam.') return;

      const video = this.$refs.Camera;
      const streamUrl = 'http://localhost:8899/cam01.m3u8';

      if (!video) return;

      if (Hls.isSupported()) {
        this.camHls = new Hls({
          lowLatencyMode: true,
          backBufferLength: 30,
        });

        this.camHls.loadSource(streamUrl);
        this.camHls.attachMedia(video);

        this.camHls.on(Hls.Events.MANIFEST_PARSED, () => {
          video.play().catch(() => {});
        });
      } else if (video.canPlayType('application/vnd.apple.mpegurl')) {
        // Safari รองรับ native
        video.src = streamUrl;
        video.play().catch(() => {});
      }
    },
  },
};
</script>

<style scoped>
.monitoring-chart {
  display: flex;
  flex-direction: column;
  align-items: end;
  width: 100%;
}

.chart-header {
  width: 100%;
  background: white;
  display: flex;
  justify-content: flex-start;
  gap: 0.5rem;
  margin-bottom: 0.5rem;
}

.bucket-selector {
  width: clamp(15%, 1vw, 30%);
}

@media (max-width: 768px) {
  .chart-header {
    width: 100%;
    flex-direction: column;
  }

  .bucket-selector {
    width: 100%;
  }

  .mobile-picker-block {
    display: flex;
    flex-wrap: wrap;
    justify-content: first baseline;
    gap: 0.5rem;
  }
}

.chart-wrapper {
  width: 100%;
  height: 300px;
}

.cam-wrapper {
  width: 100%;
  height: 494px;
  display: flex;
  justify-content: center;
}

.cam-video {
  height: 100%;
}

@media (max-width: 768px) {
  .cam-wrapper {
    width: 10px;
    height: 200px;
    justify-content: right;
  }
}
</style>
