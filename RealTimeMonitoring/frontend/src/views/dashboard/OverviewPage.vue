<template>
  <div class="dashboard-wrapper">
    <GridLayout
      v-model:layout="layout"
      :responsive-layouts="presetLayouts"
      :vertical-compact="true"
      :use-css-transforms="true"
      :is-draggable="false"
      :is-resizable="false"
      :row-height="26"
      responsive
      @breakpoint-changed="breakpointChangedEvent"
    >
      <template #item="{ item }">
        <div class="card-wrapper">
          <MetricCard
            v-if="item.i.startsWith('metric')"
            :data="widgetsData[item.i]"
          />
          <ChartCard
            v-else-if="item.i.startsWith('chart')"
            :data="widgetsData[item.i]"
          />
          <ListCard
            v-else-if="item.i.startsWith('list')"
            :data="widgetsData[item.i]"
          />
        </div>
      </template>
    </GridLayout>
  </div>
</template>

<script>
import api from '../../api/axios';

import { GridLayout } from 'grid-layout-plus';
import MetricCard from '../../components/molecules/dashboard/MetricCard.vue';
import ChartCard from '../../components/molecules/dashboard/ChartCard.vue';
import ListCard from '../../components/molecules/dashboard/ListCard.vue';

const lgLayout = [
  //cols = 12
  { x: 0, y: 0, w: 3, h: 4, i: 'metric-1' },
  { x: 3, y: 0, w: 3, h: 4, i: 'metric-2' },
  { x: 6, y: 0, w: 3, h: 4, i: 'metric-3' },
  { x: 9, y: 0, w: 3, h: 4, i: 'metric-4' },
  { x: 0, y: 4, w: 6, h: 10, i: 'chart-1' },
  { x: 6, y: 4, w: 6, h: 10, i: 'chart-2' },
  { x: 0, y: 14, w: 6, h: 10, i: 'chart-3' },
  { x: 6, y: 14, w: 6, h: 10, i: 'list-1' },
];
const mdLayout = [
  //cols = 10
  { x: 0, y: 0, w: 5, h: 4, i: 'metric-1' },
  { x: 5, y: 0, w: 5, h: 4, i: 'metric-2' },
  { x: 0, y: 4, w: 5, h: 4, i: 'metric-3' },
  { x: 5, y: 4, w: 5, h: 4, i: 'metric-4' },
  { x: 0, y: 8, w: 10, h: 10, i: 'chart-1' },
  { x: 0, y: 18, w: 10, h: 10, i: 'chart-2' },
  { x: 0, y: 28, w: 10, h: 10, i: 'chart-3' },
  { x: 0, y: 28, w: 10, h: 10, i: 'list-1' },
];
const smLayout = [
  //cols = 6
  { x: 0, y: 0, w: 3, h: 4, i: 'metric-1' },
  { x: 3, y: 0, w: 3, h: 4, i: 'metric-2' },
  { x: 0, y: 4, w: 3, h: 4, i: 'metric-3' },
  { x: 3, y: 4, w: 3, h: 4, i: 'metric-4' },
  { x: 0, y: 8, w: 6, h: 10, i: 'chart-1' },
  { x: 0, y: 18, w: 6, h: 10, i: 'chart-2' },
  { x: 0, y: 28, w: 6, h: 10, i: 'chart-3' },
  { x: 0, y: 38, w: 6, h: 10, i: 'list-1' },
];
const xsLayout = [
  //cols = 4
  { x: 0, y: 0, w: 2, h: 4, i: 'metric-1' },
  { x: 2, y: 0, w: 2, h: 4, i: 'metric-2' },
  { x: 0, y: 4, w: 2, h: 4, i: 'metric-3' },
  { x: 2, y: 4, w: 2, h: 4, i: 'metric-4' },
  { x: 0, y: 14, w: 4, h: 10, i: 'chart-1' },
  { x: 0, y: 24, w: 4, h: 10, i: 'chart-2' },
  { x: 0, y: 34, w: 4, h: 10, i: 'chart-3' },
  { x: 0, y: 44, w: 4, h: 10, i: 'list-1' },
];
const xxsLayout = [
  //cols = 2
  { x: 0, y: 0, w: 2, h: 4, i: 'metric-1' },
  { x: 0, y: 4, w: 2, h: 4, i: 'metric-2' },
  { x: 0, y: 8, w: 2, h: 4, i: 'metric-3' },
  { x: 0, y: 12, w: 2, h: 4, i: 'metric-4' },
  { x: 0, y: 16, w: 2, h: 10, i: 'chart-1' },
  { x: 0, y: 26, w: 2, h: 10, i: 'chart-2' },
  { x: 0, y: 36, w: 2, h: 10, i: 'chart-3' },
  { x: 0, y: 46, w: 2, h: 10, i: 'list-1' },
];

export default {
  name: 'OverviewPage',
  components: {
    GridLayout,
    MetricCard,
    ChartCard,
    ListCard,
  },
  data() {
    return {
      layout: lgLayout,
      presetLayouts: {
        lg: lgLayout, //1200, 12cols
        md: mdLayout, //996, 10cols
        sm: smLayout, //768, 6cols
        xs: xsLayout, //480, 4cols
        xxs: xxsLayout, //0, 2cols
      },
      widgetsData: {
        'metric-1': {},
        'metric-2': {},
        'metric-3': {},
        'metric-4': {},
        'chart-1': {},
        'chart-2': {},
        'chart-3': {},
        'list-1': {},
      },
      dateRange: ['2025-10-01T00:00:00', '2025-10-07T00:00:00'],
    };
  },
  async created() {
    this.fetchOverview();
  },
  methods: {
    breakpointChangedEvent(newBreakpoint) {
      console.log(`Breakpoint changed to: ${newBreakpoint}`);
    },
    async fetchOverview() {
      const params = {};

      if (this.dateRange && this.dateRange.length === 2) {
        params.from = this.dateRange[0];
        params.to = this.dateRange[1];
      }

      const res = await api.get('/api/dashboard/overview', { params });
      const d = res.data;

      this.widgetsData['metric-1'] = d.avgTemperature;
      this.widgetsData['metric-2'] = d.avgHumidity;
      this.widgetsData['metric-3'] = d.avgPowerUsage;
      this.widgetsData['metric-4'] = d.activeUsers;

      this.widgetsData['chart-1'] = d.temperatureChart;
      this.widgetsData['chart-2'] = d.powerChart;
      this.widgetsData['chart-3'] = d.humidityChart;

      this.widgetsData['list-1'] = d.recentEvents;
    },
  },
};
</script>

<style scoped>
.dashboard-wrapper {
  display: grid;
  grid-template-rows: auto;
  align-items: start;
}

:deep(.vgl-item:not(.vgl-item--placeholder)) {
  transition: all 0.2s ease-in-out;
}

.card-wrapper {
  width: 100%;
  height: 100%;
  background-color: white;
  border-radius: 5px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
  overflow: hidden;
  transition: all 0.15s ease-in-out;
  transform: translateY(0);
}

.card-wrapper:hover {
  transform: translateY(-4px) scale(1.001);
  box-shadow: 0 8px 20px rgba(0, 0, 0, 0.12);
}

@keyframes cardFadeIn {
  0% {
    opacity: 0;
    transform: translateY(10px);
  }
  100% {
    opacity: 1;
    transform: translateY(0);
  }
}

.card-wrapper {
  animation: cardFadeIn 0.4s ease-in-out;
}
</style>
