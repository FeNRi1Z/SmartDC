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
  { x: 0, y: 14, w: 6, h: 10, i: 'list-1' },
  { x: 6, y: 14, w: 6, h: 10, i: 'list-2' },
];

const mdLayout = [
  //cols = 10
  { x: 0, y: 0, w: 5, h: 4, i: 'metric-1' },
  { x: 5, y: 0, w: 5, h: 4, i: 'metric-2' },
  { x: 0, y: 4, w: 5, h: 4, i: 'metric-3' },
  { x: 5, y: 4, w: 5, h: 4, i: 'metric-4' },
  { x: 0, y: 8, w: 10, h: 10, i: 'chart-1' },
  { x: 0, y: 18, w: 10, h: 10, i: 'chart-2' },
  { x: 0, y: 28, w: 10, h: 10, i: 'list-1' },
  { x: 0, y: 38, w: 10, h: 10, i: 'list-2' },
];

const smLayout = [
  //cols = 6
  { x: 0, y: 0, w: 3, h: 4, i: 'metric-1' },
  { x: 3, y: 0, w: 3, h: 4, i: 'metric-2' },
  { x: 0, y: 4, w: 3, h: 4, i: 'metric-3' },
  { x: 3, y: 4, w: 3, h: 4, i: 'metric-4' },
  { x: 0, y: 8, w: 6, h: 10, i: 'chart-1' },
  { x: 0, y: 18, w: 6, h: 10, i: 'chart-2' },
  { x: 0, y: 28, w: 6, h: 10, i: 'list-1' },
  { x: 0, y: 38, w: 6, h: 10, i: 'list-2' },
];

const xsLayout = [
  //cols = 4
  { x: 0, y: 0, w: 2, h: 4, i: 'metric-1' },
  { x: 2, y: 0, w: 2, h: 4, i: 'metric-2' },
  { x: 0, y: 4, w: 2, h: 4, i: 'metric-3' },
  { x: 2, y: 4, w: 2, h: 4, i: 'metric-4' },
  { x: 0, y: 14, w: 4, h: 10, i: 'chart-1' },
  { x: 0, y: 24, w: 4, h: 10, i: 'chart-2' },
  { x: 0, y: 34, w: 4, h: 10, i: 'list-1' },
  { x: 0, y: 44, w: 4, h: 10, i: 'list-2' },
];

const xxsLayout = [
  //cols = 2
  { x: 0, y: 0, w: 2, h: 4, i: 'metric-1' },
  { x: 0, y: 4, w: 2, h: 4, i: 'metric-2' },
  { x: 0, y: 8, w: 2, h: 4, i: 'metric-3' },
  { x: 0, y: 12, w: 2, h: 4, i: 'metric-4' },
  { x: 0, y: 16, w: 2, h: 10, i: 'chart-1' },
  { x: 0, y: 26, w: 2, h: 10, i: 'chart-2' },
  { x: 0, y: 36, w: 2, h: 10, i: 'list-1' },
  { x: 0, y: 46, w: 2, h: 10, i: 'list-2' },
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
        'metric-1': {
          title: 'Avg. Temperature',
          value: '21.05°C',
          change: '+0.1% from last month',
          icon: 'device_thermostat',
        },
        'metric-2': {
          title: 'Avg. Humidity',
          value: '54.5% RH',
          change: '-0.1% from last month',
          icon: 'humidity_mid',
        },
        'metric-3': {
          title: 'Avg. Power Usage',
          value: '555 W',
          change: '-19% from last month',
          icon: 'bolt',
        },
        'metric-4': {
          title: 'Active Users',
          value: '573',
          change: '+201 since last month',
          icon: 'person',
        },
        'chart-1': {
          title: 'Temperature Overview (October, 2025)',
          categories: [
            '1 Oct',
            '2 Oct',
            '3 Oct',
            '4 Oct',
            '5 Oct',
            '6 Oct',
            '7 Oct',
            '8 Oct',
            '9 Oct',
            '10 Oct',
            '11 Oct',
            '12 Oct',
            '13 Oct',
            '14 Oct',
            '15 Oct',
            '16 Oct',
            '17 Oct',
            '18 Oct',
            '19 Oct',
            '20 Oct',
          ],
          series: [
            {
              name: 'Temperature (˚C)',
              data: [
                22, 22.5, 23, 23.2, 22.8, 22.5, 23.5, 24, 24.5, 24.2, 24, 23.8,
                24.5, 25, 24.8, 24.5, 24, 23.5, 23, 22.5,
              ],
            },
          ],
          color: '#EE6666',
        },
        'chart-2': {
          title: 'Power Usage Overview (October, 2025)',
          categories: [
            '1 Oct',
            '2 Oct',
            '3 Oct',
            '4 Oct',
            '5 Oct',
            '6 Oct',
            '7 Oct',
            '8 Oct',
            '9 Oct',
            '10 Oct',
            '11 Oct',
            '12 Oct',
            '13 Oct',
            '14 Oct',
            '15 Oct',
            '16 Oct',
            '17 Oct',
            '18 Oct',
            '19 Oct',
            '20 Oct',
          ],
          series: [
            {
              name: 'Power (W)',
              data: [
                550, 560, 555, 570, 580, 575, 565, 550, 540, 545, 555, 560, 580,
                590, 600, 595, 585, 570, 560, 550,
              ],
            },
          ],
          color: '#FAC858',
        },
        'list-1': {
          title: 'Recent Events',
          items: [
            'CPU load high on Server #5',
            'Server #1 rebooted',
            "User 'dave' logged in from new IP",
            'High temperature alert on Rack 3',
            "Firewall rule 'HTTP-Inbound' updated",
            "New user 'eve.f' registered",
          ],
        },
        'list-2': {
          title: 'Recent Users',
          items: [
            'Alice W.',
            'Bob J.',
            'Charlie K.',
            'David L.',
            'Eve F.',
            'Frank G.',
          ],
        },
      },
    };
  },
  methods: {
    breakpointChangedEvent(newBreakpoint) {
      console.log(`Breakpoint changed to: ${newBreakpoint}`);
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
