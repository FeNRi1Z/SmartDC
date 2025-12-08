<template>
  <div class="chart-card">
    <h3 class="widget-title">{{ data.title }}</h3>
    <v-chart v-if="chartReady" class="chart" :option="chartOption" autoresize />
  </div>
</template>

<script>
import { nextTick } from 'vue';

import { use } from 'echarts/core';
import { CanvasRenderer } from 'echarts/renderers';
import { LineChart } from 'echarts/charts';
import {
  TitleComponent,
  TooltipComponent,
  LegendComponent,
  GridComponent,
  ToolboxComponent,
} from 'echarts/components';
import VChart from 'vue-echarts';

use([
  CanvasRenderer,
  LineChart,
  TitleComponent,
  TooltipComponent,
  LegendComponent,
  GridComponent,
  ToolboxComponent,
]);

export default {
  name: 'ChartCard',
  components: {
    VChart,
  },
  props: {
    data: {
      type: Object,
      required: true,
    },
  },
  data() {
    return {
      chartReady: false,
    };
  },
  computed: {
    chartOption() {
      return {
        backgroundColor: 'transparent',

        title: {
          show: false,
          text: 'Title Text',
          subtext: 'Subtitle Text',
          left: 'center', // 'left', 'right', 'center'
          top: 'auto', // 'top', 'middle', 'bottom', pixel
          textStyle: {
            color: '#333',
            fontSize: 18,
            fontWeight: 'bold',
          },
          subtextStyle: {
            color: '#aaa',
            fontSize: 12,
          },
        },

        legend: {
          show: true,
          orient: 'horizontal', // 'horizontal', 'vertical'
          bottom: 0, // 'top', 'bottom', 'left', 'right', pixel
          left: 'center',
          icon: 'circle', // 'circle', 'rect', 'roundRect', 'triangle', 'diamond', 'pin', 'arrow'
          itemWidth: 10,
          itemHeight: 10,
          textStyle: {
            color: '#666',
          },
        },

        grid: {
          show: false,
          top: '10%',
          bottom: '15%',
          left: '3%',
          right: '4%',
          containLabel: true,
          borderColor: '#ccc',
          borderWidth: 1,
        },

        toolbox: {
          show: false,
          feature: {
            dataZoom: { yAxisIndex: 'none' },
            restore: {},
            saveAsImage: {},
            magicType: { type: ['line', 'bar'] },
          },
        },

        tooltip: {
          show: true,
          trigger: 'axis',
          axisPointer: {
            type: 'cross',
            label: {
              backgroundColor: '#365885',
            },
          },
        },

        xAxis: {
          type: 'category', // 'category', 'value', 'time', 'log'
          data: this.data.categories || [],
          boundaryGap: false,
          axisLine: {
            show: true,
            lineStyle: {
              color: 'grey',
            },
          },
          axisTick: {
            show: true,
            alignWithLabel: true,
          },
          axisLabel: {
            color: 'black',
          },
          splitLine: {
            show: false,
          },
        },

        yAxis: {
          type: 'value',
          axisLabel: {
            color: '#666',
            // formatter: '{value} °C'
          },
          splitLine: {
            show: true,
            lineStyle: {
              color: 'grey',
              type: 'dashed',
            },
          },
        },

        // dataZoom: [
        //   {
        //     type: "inside",
        //     start: 0,
        //     end: 100,
        //   },
        //   {
        //     type: "slider",
        //     start: 0,
        //     end: 100,
        //     height: 20,
        //     bottom: 30,
        //   },
        // ],

        series: (this.data.series || []).map((seriesItem) => ({
          ...seriesItem,
          type: 'line', // 'line', 'bar', 'pie', 'scatter', 'radar'
          smooth: true,
          showSymbol: false,
          symbol: 'circle', // 'circle', 'rect', 'triangle', 'pin'
          symbolSize: 6,
          lineStyle: {
            width: 2,
            // color: ["#5470C6", "#91CC75"][index], // line color
          },
          itemStyle: {
            // สไตล์ของจุด
            // color: // point color
          },
          areaStyle: {
            opacity: 0.1,
          },
          emphasis: {
            // hover style
            focus: 'series',
            lineStyle: {
              width: 4,
            },
          },
          tooltip: {
            valueFormatter: (value) => Number(value).toFixed(2),
          },
        })),

        color: this.data.color,

        animation: true,
        animationDuration: 1000,
        animationEasing: 'cubicOut',
      };
    },
  },
  mounted() {
    nextTick(() => {
      this.chartReady = true;
    });
  },
};
</script>

<style scoped>
.chart-card {
  display: flex;
  flex-direction: column;
  padding: 1rem;
  height: 100%;
}

.widget-title {
  font-size: 1.2rem;
  font-weight: 600;
  margin: 0 0 1rem 0;
  color: black;
}

.chart {
  flex-grow: 1;
  min-height: 0;
}
</style>
