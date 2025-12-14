<template>
  <div class="dashboard-container">
    <h1>Dashboard</h1>
    <GridLayout
      :layout="currentLayout"
      :col-num="colNum"
      :row-height="
        { lg: 125, md: 125, sm: 135, xs: 125, xxs: 115 }[currentBreakpoint]
      "
      :is-draggable="false"
      :is-resizable="false"
      :responsive="true"
      :breakpoints="{ lg: 1200, md: 996, sm: 768, xs: 480, xxs: 0 }"
      :cols="{ lg: 8, md: 8, sm: 4, xs: 2, xxs: 1 }"
      @breakpoint-changed="onBreakpointChanged"
    >
      <GridItem
        v-for="item in currentLayout"
        :key="item.i"
        :x="item.x"
        :y="item.y"
        :w="item.w"
        :h="item.h"
        :i="item.i"
      >
        <div v-if="item.i === 'service-overview'" class="service-desktop">
          <p class="header-each">Rack Information</p>
          <el-scrollbar height="250px">
            <el-table
              :data="tableRack"
              :header-cell-style="{
                backgroundColor: 'var(--foundationprimarynormal)',
                color: 'var(--foundation-septenarylight-hover)',
                fontWeight: 'bold',
                textAlign: 'left',
                fontSize: 'clamp(12px, 16px, 20px)',
                height: '60px',
              }"
              :cell-style="cellStyle"
              :row-style="{ height: '40px' }"
              highlight-current-row
              @current-change="handleCurrentChangeRack"
              :row-class-name="tableRowClassName"
            >
              <el-table-column label="Rack" min-width="40px">
                <template #default="scope">
                  <strong>{{ scope.row.rack_name }}</strong>
                </template>
              </el-table-column>
              <el-table-column label="Location">
                <template #default="scope">
                  Room
                  {{ scope.row.room_name }}
                </template>
              </el-table-column>
              <el-table-column label="Bandwidth">
                <template #default="scope">
                  {{
                    showValue(
                      scope.row.package_bandwidth_?.packages_?.value,
                      scope.row.package_bandwidth_?.packages_?.service_type_
                        ?.unit
                    )
                  }}
                </template>
              </el-table-column>
              <el-table-column label="Current Draw Cap">
                <template #default="scope">
                  {{
                    showValue(
                      scope.row.package_colocation_?.packages_?.value,
                      scope.row.package_colocation_?.packages_?.service_type_
                        ?.unit
                    )
                  }}
                </template>
              </el-table-column>
            </el-table>
          </el-scrollbar>
        </div>

        <div v-if="item.i === 'service-overview'" class="service-mobile">
          <p class="service-overview-mobile">Service Overview</p>
          <el-scrollbar height="480px" width="400px">
            <el-card
              v-for="(item, index) in tableRack"
              :key="index"
              class="card-service"
            >
              <div class="top-content">
                <h1 class="name-rack">Rack {{ item.rack_name }}</h1>
                <p class="location-rack">
                  {{ item.room_name }}
                </p>
              </div>
              <p class="bandwidth-rack">
                Bandwidth:
                {{
                  showValue(
                    item.package_bandwidth_?.packages_?.value,
                    item.package_bandwidth_?.packages_?.service_type_?.unit
                  )
                }}
              </p>
              <p class="current-rack">
                Current Draw Cap:
                {{
                  showValue(
                    item.package_colocation_?.packages_?.value,
                    item.package_colocation_?.packages_?.service_type_?.unit
                  )
                }}
              </p>
            </el-card>
          </el-scrollbar>
        </div>
        <div v-if="item.i === 'summary'" class="summary-content">
          <el-card class="card-current-bill">
            <p class="header-summary">Current Monthly Bill</p>
            <p class="body-summary">{{ currentBill }} Baht</p>
          </el-card>
          <el-card class="card-total-rack">
            <p class="header-summary">Total Racks</p>
            <p class="body-summary">{{ tableRack.length }}</p>
          </el-card>
          <el-card class="avg-bandwidth">
            <p class="header-summary">Average Bandwidth</p>
            <span class="body-summary">{{ averageBandwidth }}</span>
            <span>{{ bandwidthUnit }}</span>
          </el-card>
          <el-card class="avg-current-draw-cap">
            <p class="header-summary">Average Current Draw Cap</p>
            <span class="body-summary">{{ averageCurrentDrawCap }}</span>
            <span>{{ currentDrawCapUnit }}</span>
          </el-card>
        </div>

        <div v-if="item.i === 'table-events'" class="event-desktop">
          <p class="header-each">Recent Events</p>
          <el-scrollbar height="780px">
            <el-table
              :data="taskStore.tableEvent.slice(0, 5)"
              :header-cell-style="{
                backgroundColor: 'var(--foundationprimarynormal)',
                color: 'var(--foundation-septenarylight-hover)',
                fontWeight: 'bold',
                textAlign: 'left',
                fontSize: '16px',
                height: '60px',
              }"
              :cell-style="cellStyle"
              :row-style="{ height: '40px' }"
              highlight-current-row
              @current-change="handleCurrentChangeEvent"
              :row-class-name="tableRowClassName"
            >
              <el-table-column label="Rack" min-width="80px">
                <template #default="scope">
                  <strong>{{ scope.row.rack_.rack_name }}</strong>
                </template>
              </el-table-column>
              <el-table-column label="Details" min-width="200px">
                <template #default="scope">
                  Change
                  {{ scope.row.to_package_?.service_type_?.type_name }} package
                  to {{ scope.row.to_package_?.value }}
                  {{ scope.row.to_package_?.service_type_?.unit }}
                </template>
              </el-table-column>
              <el-table-column
                prop="status"
                label="Status"
                align="center"
                class-name="status-column-center"
                min-width="120px"
              >
                <template #default="scope">
                  <el-tag
                    :style="{
                      backgroundColor: getStatusBackgroundColor(
                        scope.row.status
                      ),
                      color: getStatusColor(scope.row.status),
                    }"
                    disable-transitions
                  >
                    {{ scope.row.status }}
                  </el-tag>
                </template>
              </el-table-column>
            </el-table>
          </el-scrollbar>
        </div>

        <div v-if="item.i === 'table-events'" class="events-mobile">
          <p class="all-event">All Events</p>
          <el-card
            v-for="(item, index) in taskStore.tableEvent.slice(0, 5)"
            :key="index"
            :style="{
              color: getStatusBackgroundColor(item.status),
            }"
          >
            <div class="bottom-detail">
              <span class="material-symbols-outlined unread-dot"> circle </span>
              <p class="recent">
                Change {{ item.to_package_?.service_type_?.type_name }} package
                to {{ item.to_package_?.value }}
                {{ item.to_package_?.service_type_?.unit }} #{{
                  item.rack_.rack_name
                }}
              </p>
            </div>
          </el-card>
        </div>
        <div v-if="item.i === 'usage-monitoring'" class="usage-monitoring">
          <p class="usage-header">Usage Monitoring</p>
          <div class="graph-all">
            <div class="graph-current">
              <div class="header-graph">
                <p class="title-usage">Current Usage</p>
                <el-date-picker
                  v-model="datepickCurrentDrawCap"
                  type="daterange"
                  range-separator="to"
                  start-placeholder="Start date"
                  end-placeholder="End date"
                />
              </div>
              <v-chart class="chart" :option="currentDrawCapUsage" autoresize />
            </div>
            <div class="graph-bandwidth">
              <div class="header-graph">
                <p class="title-usage">Bandwidth Usage</p>
                <el-date-picker
                  v-model="datepickBandwidth"
                  type="daterange"
                  range-separator="to"
                  start-placeholder="Start date"
                  end-placeholder="End date"
                />
              </div>
              <v-chart class="chart" :option="bandwidthUsage" autoresize />
            </div>
          </div>
        </div>
      </GridItem>
    </GridLayout>
  </div>
</template>

<script>
import axios from "axios";
import { useTaskStore } from "../Stores/TaskStore";
import { GridLayout, GridItem } from "grid-layout-plus";
import { use } from "echarts/core";
import { CanvasRenderer } from "echarts/renderers";
import { LineChart } from "echarts/charts";
import {
  GridComponent,
  TitleComponent,
  TooltipComponent,
  LegendComponent,
} from "echarts/components";
import VChart, { THEME_KEY } from "vue-echarts";
import { color } from "echarts";
use([
  CanvasRenderer,
  LineChart,
  GridComponent,
  TitleComponent,
  TooltipComponent,
  LegendComponent,
]);
export default {
  name: "Dashboard",
  data() {
    return {
      colNum: 8,
      currentBreakpoint: "lg",
      layout: {
        lg: [
          { x: 0, y: 0, w: 8, h: 1, i: "summary" },
          { x: 0, y: 1, w: 4, h: 2, i: "service-overview" },
          { x: 4, y: 1, w: 4, h: 3, i: "table-events" },
          { x: 0, y: 4, w: 8, h: 3, i: "usage-monitoring" },
        ],
        md: [
          { x: 0, y: 0, w: 8, h: 1, i: "summary" },
          { x: 0, y: 1, w: 4, h: 2, i: "service-overview" },
          { x: 4, y: 1, w: 4, h: 3, i: "table-events" },
          { x: 0, y: 4, w: 8, h: 5, i: "usage-monitoring" },
        ],
        sm: [
          { x: 0, y: 0, w: 4, h: 1, i: "summary" },
          { x: 0, y: 1, w: 2, h: 2, i: "service-overview" },
          { x: 2, y: 1, w: 2, h: 3, i: "table-events" },
          { x: 0, y: 4, w: 4, h: 5, i: "usage-monitoring" },
        ],
        xs: [
          { x: 0, y: 0, w: 2, h: 1, i: "summary" },
          { x: 0, y: 1, w: 2, h: 2, i: "service-overview" },
          { x: 0, y: 3, w: 2, h: 3, i: "table-events" },
          { x: 0, y: 8, w: 2, h: 3, i: "usage-monitoring" },
        ],
        xxs: [
          { x: 0, y: 0, w: 1, h: 2, i: "summary" },
          { x: 0, y: 2, w: 1, h: 4, i: "service-overview" },
          { x: 0, y: 6, w: 1, h: 5, i: "table-events" },
          { x: 0, y: 11, w: 1, h: 5, i: "usage-monitoring" },
        ],
      },
      currentRow: null,
      tableRack: [],
      tableEvents: [],
      currentBill: 0,
      datepickBandwidth: null,
      datepickCurrentDrawCap: null,
      averageCurrentDrawCap: 0,
      averageBandwidth: 0,
      currentDrawCapUnit: "",
      bandwidthUnit: "",
      currentDrawCapUsage: {
        title: {
          text: "Current Draw Cap Usage Over 7 days",
          textStyle: this.chartTitle,
        },
        tooltip: {
          trigger: "axis",
        },
        xAxis: {
          type: "category",
          data: [],
        },
        yAxis: {
          type: "value",
          scale: true,
          splitNumber: 3,
        },
        series: [],
      },
      bandwidthUsage: {
        title: {
          text: "Bandwidth Usage Over 7 days",
          textStyle: this.chartTitle,
        },
        tooltip: {
          trigger: "axis",
        },
        xAxis: {
          type: "category",
          data: [],
        },
        yAxis: {
          type: "value",
          scale: true,
          splitNumber: 3,
        },
        legend: {
          data: [],
        },
        series: [],
      },
    };
  },
  setup() {
    const taskStore = useTaskStore();
    return { taskStore };
  },
  components: {
    GridLayout,
    GridItem,
    VChart,
  },
  provide: {
    [THEME_KEY]: "light",
  },
  computed: {
    currentLayout() {
      return this.layout[this.currentBreakpoint] || this.layout.lg;
    },
    getStatusBackgroundColor() {
      return (status) => {
        if (status === "Pending") {
          return "#ffc425"; // สีที่คุณกำหนด
        } else if (status === "Canceled") {
          return "#a200ff";
        } else if (status === "In Progress") {
          return "#00aedb";
        } else if (status === "Not Approved") {
          return "#f47835";
        } else if (status === "Success") {
          return "#8ec127";
        } else if (status === "Unsuccess") {
          return "#d41243";
        }
        return "#7F7F7F"; // Default color (เดิมคือสีเทา)
      };
    },
    getStatusColor() {
      return (status) => {
        if (status === "Pending") {
          return "var(--foundationprimarydark-hover)"; // สีที่คุณกำหนด
        }
        return "var(--foundation-senarylight-hover)"; // Default color (เดิมคือสีเทา)
      };
    },
    chartTitle() {
      const width = window.innerWidth;
      if (width < 820) {
        return {
          fontSize: 26,
        };
      } else if (width > 820 && width < 900) {
        return {
          fontSize: 8,
        };
      } else if (width < 1200) {
        return {
          fontSize: 18,
        };
      } else {
        return {
          fontSize: 14,
        };
      }
    },
  },
  methods: {
    showValue(value, unit) {
      if (value == null || unit == null) {
        return "N/A";
      }
      return `${value} ${unit}`;
    },
    cellStyle({ row }) {
      if (row === this.currentRow) {
        return {
          backgroundColor: "var(--foundation-quinarynormal)",
        };
      }
    },
    handleCurrentChangeEvent(val) {
      console.log("Selected Event Row:", val);
      this.currentRow = val;
      this.taskStore.selectEventRow = this.currentRow.id;
      console.log("Selected Event ID:", this.taskStore.selectEventRow);
      this.$router.push("/Events");
    },
    handleCurrentChangeRack(val) {
      this.currentRow = val;
    },
    tableRowClassName({ row }) {
      return row === this.currentRow ? "custom-current-row" : "";
    },
    onBreakpointChanged(newBreakpoint) {
      this.currentBreakpoint = newBreakpoint;
      console.log("Breakpoint changed to:", newBreakpoint);
      const colsMap = { lg: 8, md: 8, sm: 4, xs: 2, xxs: 1 };
      this.colNum = colsMap[newBreakpoint] || 8;
    },
    fetchUsageData(resourceType, startDate, endDate) {
      return axios.get(
        "http://localhost:5182/api/Rack/GetResourceUsageByType",
        {
          params: {
            resourceType: resourceType,
            startDate: startDate,
            endDate: endDate,
          },
        }
      );
    },
    fillChartData(chartOption, usageTable) {
      if (!usageTable || usageTable.length === 0) {
        chartOption.xAxis.data = [];
        chartOption.series = [];
        return;
      }
      let unit = usageTable[0].resource_usage_[0].service_type_.unit;
      chartOption.yAxis.name = unit;

      chartOption.xAxis.data = usageTable[0].resource_usage_.map((entry) =>
        new Date(entry.timestamp).toLocaleString("th-TH", {
          month: "short",
          day: "numeric",
          year: "numeric",
        })
      );
      const seriesData = usageTable.map((rackGroup) => {
        const lineData = rackGroup.resource_usage_.map((entry) => entry.volume);
        return {
          name: rackGroup.rack_name,
          data: lineData,
          type: "line",
          label: {
            show: true,
            position: "top",
          },
        };
      });
      chartOption.series = seriesData;
    },
    fetchAverageResource() {
      return axios.get(
        "http://localhost:5182/api/Rack/GetAverageResourceValue"
      );
    },
  },
  watch: {
    async datepickBandwidth(value) {
      let startDate = null;
      let endDate = null;
      if (value && value.length === 2) {
        startDate = new Date(value[0]);
        endDate = new Date(value[1]);
        try {
          const response = await this.fetchUsageData(
            "Bandwidth",
            startDate,
            endDate
          );
          this.fillChartData(this.bandwidthUsage, response.data.data);
        } catch (error) {
          console.error("Error fetching bandwidth usage:", error);
        }
      }
    },
    async datepickCurrentDrawCap(value) {
      let startDate = null;
      let endDate = null;
      if (value && value.length === 2) {
        startDate = new Date(value[0]);
        endDate = new Date(value[1]);
        try {
          const response = await this.fetchUsageData(
            "Colocation",
            startDate,
            endDate
          );
          this.fillChartData(this.currentDrawCapUsage, response.data.data);
        } catch (error) {
          console.error("Error fetching current draw capacity usage:", error);
        }
      }
    },
  },
  async created() {
    // --- ก้อนที่ 1: ดึง Rack (ไม่เกี่ยวกับกราฟ ไม่เกี่ยวกับบิล) ---
    try {
      const response = await axios.get(
        "http://localhost:5182/api/Rack/GetAllRacksForUser"
      );
      this.tableRack = response.data?.data || [];
    } catch (error) {
      console.error("Error fetching racks:", error);
    }

    // --- ก้อนที่ 2: ดึงกราฟ (ถ้าพัง หรือไม่มีค่า ให้มันจบแค่ในนี้) ---
    try {
      // Bandwidth
      const responseBandwidth = await this.fetchUsageData(
        "Bandwidth",
        null,
        null
      );
      // ส่ง [] ไปถ้า data เป็น null เพื่อกันบึ้ม
      this.fillChartData(
        this.bandwidthUsage,
        responseBandwidth.data?.data || []
      );

      // Colocation
      const responseColo = await this.fetchUsageData("Colocation", null, null);
      this.fillChartData(
        this.currentDrawCapUsage,
        responseColo.data?.data || []
      );
    } catch (error) {
      console.error("Error fetching graphs:", error);
      // ถึงกราฟ Error บรรทัดข้างล่าง (ก้อนที่ 3) ก็จะยังทำงานต่อได้!
    }

    // --- ก้อนที่ 3: ดึงบิลและค่าเฉลี่ย (ทำงานต่อแน่นอน 100% แม้กราฟจะว่างเปล่า) ---
    try {
      // 3.1 ค่าเฉลี่ย
      const averageResponse = await this.fetchAverageResource();
      if (averageResponse.data?.data) {
        const avg = averageResponse.data.data;
        this.averageCurrentDrawCap = avg.average_current_draw_cap || 0;
        this.currentDrawCapUnit = avg.current_draw_cap_unit || "";
        this.averageBandwidth = avg.average_bandwidth || 0;
        this.bandwidthUnit = avg.bandwidth_unit || "";
      }

      // 3.2 บิล (พระเอกของเรา)
      const responseBill = await axios.get(
        "http://localhost:5182/api/Rack/GetCurrentBill"
      );
      this.currentBill = responseBill.data?.data || 0;
    } catch (error) {
      console.error("Error fetching bill/summary:", error);
    }
  },
};
</script>

<style scoped>
.summary-content {
  display: flex;
  flex-direction: row;
  align-items: center;
  justify-content: space-between;
}
.summary-content .el-card p {
  margin-top: 5px;
  margin-bottom: 10px;
}
.summary-content .header-summary {
  margin-bottom: 15px !important;
}
.service-mobile,
.events-mobile {
  display: none;
}
.dashboard-container {
  width: 90%;
  max-width: 1400px;
  min-width: 320px;
  margin-left: auto;
  margin-right: auto;
  font-family: "Inter", Helvetica, sans-serif;
  margin-top: 3%;
}
.top-content {
  display: flex;
  gap: 140px; /* Adjust the gap between table and card */
  align-items: center; /* Aligns items to the top */
  justify-content: space-between;
}
.billing {
  width: 400px;
}
.service-overview {
  width: 650px;
}
.el-table {
  font-size: 14px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
  border-radius: 10px;
}
:deep(.el-table--border) {
  border: 1px solid var(--foundation-accentnormal);
}
:deep(.el-table--border th.el-table__cell),
:deep(.el-table--border td.el-table__cell) {
  border-right: 1px solid var(--foundation-accentnormal);
  border-bottom: 1px solid var(--foundation-accentnormal);
}
.el-card {
  width: 100%;
  max-width: 200px;
  height: 110px;
  text-align: left;
  border-radius: 10px;
  --el-card-padding: 10px;
  padding-left: 15px;
}
h1 {
  color: var(--foundationprimarynormal);
  font-size: 32px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
p {
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}
.header-each {
  font-size: 16px;
  font-weight: bold;
}
.header-summary {
  font-size: 14px;
}
.body-summary {
  font-size: 18px;
  font-weight: bold;
  margin-right: 5px;
}
.others-summary {
  font-size: 12px;
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
  color: white; /* สีตัวหนังสือ */
}
.el-tag {
  font-size: 14px;
  height: 35px;
  border-radius: 20px;
  border: 1px solid var(--foundation-accentnormal);
}
:deep(.el-table th.status-column-center .cell) {
  text-align: center !important;
}
.bottom-content,
.usage-monitoring {
  width: 100%; /* <-- เปลี่ยนเป็น 100% เพื่อให้มันเต็ม GridItem */
  height: 100%; /* <-- เพิ่มอันนี้ด้วยก็ดีครับ */
  margin-left: auto;
  margin-right: auto;
}
.graph-all {
  display: flex;
  flex-direction: row; /* สั่งให้เรียงในแนวนอน (ซ้ายไปขวา) */
  gap: 20px;
  width: 100%;
  background-color: white;
  border-radius: 10px;
}
.graph-current,
.graph-bandwidth {
  width: 48%;
}
.graph-current {
  margin-left: 2%;
}
.graph-bandwidth {
  margin-right: 2%;
}
.usage-header {
  width: 100%;
  text-align: center;
  font-size: clamp(18px, 20px, 22px);
  font-weight: bold;
}
.header-graph {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
}
.el-date-picker {
  --el-date-picker-border-color: var(--foundation-accentnormal);
  --el-date-picker-hover-border-color: var(--foundationprimarynormal);
}
.title-usage {
  margin-right: 20%;
  width: 70%;
  font-weight: bold;
}
.chart {
  width: 100%;
  height: 230px;
}
.el-card .unread-dot {
  font-variation-settings: "FILL" 1; /* <-- เพิ่มบรรทัดนี้เข้าไปครับ */
  font-size: 14px;
  margin-right: 8px;
  opacity: 1;
  transition: all 0.3s ease; /* เพิ่ม transition ให้มันนุ่มนวล */
}

@media screen and (max-width: 1050px) {
  .dashboard-container {
    width: 95%;
    padding: 0 10px;
  }
  .el-card {
    width: clamp(120px, 170px, 190px);
  }
  .el-tag {
    font-size: 12px;
  }
}
@media screen and (max-width: 810px) {
  .el-table,
  p,
  .el-tag {
    font-size: 14px;
  }
  .el-card {
    width: 150px;
  }
  .header-summary {
    font-size: clamp(10px, 14px, 16px);
  }
  .body-summary {
    font-size: clamp(14px, 18px, 20px);
    font-weight: bold;
  }
  .others-summary {
    font-size: clamp(8px, 10px, 12px);
  }
  .graph-all {
    flex-direction: column;
    align-items: center;
  }
  .graph-current,
  .graph-bandwidth {
    width: 90%;
  }
  .graph-current {
    margin-left: 0;
  }
  .usage-header {
    font-size: 16px;
  }
}
@media screen and (max-width: 510px) {
  .service-desktop,
  .event-desktop {
    display: none;
  }
  .service-mobile,
  .events-mobile,
  .summary-content {
    display: flex; /* <-- เปลี่ยนเป็น flex */
    flex-wrap: wrap; /* <-- เพิ่ม: เพื่อให้ขึ้นบรรทัดใหม่ได้ */
    gap: 10px; /* <-- เพิ่ม: เพื่อสร้างช่องไฟ 10px ทั้งแนวนอนและแนวตั้ง */
  }
  .service-mobile .el-scrollbar {
    width: 100%;
  }
  .service-overview-mobile,
  .all-event {
    width: 100%;
  }
  .summary-content .el-card {
    max-width: 160px;
    height: 80px;
  }
  .header-summary {
    font-size: clamp(10px, 14px, 16px);
  }
  .body-summary {
    font-size: clamp(14px, 16px, 18px);
    font-weight: bold;
  }
  .others-summary {
    font-size: clamp(8px, 10px, 12px);
  }
  h1 {
    font-size: 16px;
  }
  .events-mobile .el-card {
    height: 60px;
    align-items: center;
  }
  .events-mobile .el-card .bottom-detail p {
    margin-bottom: 5px !important;
  }
  :deep(.el-card__body) {
    padding-top: 0px;
  }
  .unread-dot {
    margin-right: 3%;
  }
  .el-card {
    padding: 10px;
    margin-bottom: 10px;
    width: 90%;
    max-width: 420px;
  }
  .card-service {
    padding: 5px;
  }
  .top-content {
    margin-top: 5px;
    display: flex;
    height: 35px;
  }
  .recent {
    width: 100%;
  }
  .bottom-detail {
    display: flex;
    align-items: center;
  }
  .current-rack,
  .bandwidth-rack {
    font-size: 13px;
  }
  .title-usage {
    width: 45%;
    font-size: 14px;
  }
  :deep(.el-date-editor .el-range-input) {
    font-size: 12px !important;
  }
}
</style>
