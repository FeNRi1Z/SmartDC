<template>
  <div class="dashboard-container">
    <h1>Dashboard</h1>
    <GridLayout
      :layout="currentLayout"
      :col-num="colNum"
      :row-height="150"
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
          <p>Service Overview</p>
          <el-scrollbar height="220px">
            <el-table
              :data="tableRack"
              border
              :header-cell-style="{
                backgroundColor: 'var(--foundationprimarynormal)',
                color: 'var(--foundation-septenarylight-hover)',
                fontWeight: 'bold',
                textAlign: 'left',
                fontSize: 'clamp(16px,20px,24px)',
                height: '80px',
              }"
              :row-style="{ height: '40px' }"
              highlight-current-row
              @current-change="handleCurrentChange"
              :row-class-name="tableRowClassName"
            >
              <el-table-column prop="rack" label="Rack" />
              <el-table-column prop="location" label="Location" />
              <el-table-column prop="bandwidth" label="Bandwidth" />
              <el-table-column prop="current" label="Current Draw Cap" />
            </el-table>
          </el-scrollbar>
        </div>

        <div v-if="item.i === 'service-overview'" class="service-mobile">
          <p class="service-overview-mobile">Service Overview</p>
          <el-card v-for="(item, index) in tableRack" :key="index">
            <div class="top-content">
              <h3 class="name-rack">Rack {{ item.rack }}</h3>
              <p class="location-rack">{{ item.location }}</p>
            </div>
            <p class="bandwidth-rack">Bandwidth: {{ item.bandwidth }}</p>
            <p class="current-rack">Current Draw Cap: {{ item.current }}</p>
          </el-card>
        </div>

        <div v-if="item.i === 'billing'">
          <p>Billing</p>
          <el-card class="card-current-package">
            <p>Current Bill</p>
            <p>XX.XX</p>
            <p>due: 15/12/2025</p>
          </el-card>
        </div>

        <div v-if="item.i === 'table-events'" class="event-desktop">
          <p>All Events</p>
          <el-scrollbar height="310px">
            <el-table
              :data="tableEvents"
              border
              :header-cell-style="{
                backgroundColor: 'var(--foundationprimarynormal)',
                color: 'var(--foundation-septenarylight-hover)',
                fontWeight: 'bold',
                textAlign: 'left',
                fontSize: 'clamp(16px,20px,24px)',
                height: '80px',
              }"
              :row-style="{ height: '40px' }"
              highlight-current-row
              @current-change="handleCurrentChange"
              :row-class-name="tableRowClassName"
            >
              <el-table-column prop="recent" label="Recent Events" />
              <el-table-column
                prop="status"
                label="Status"
                align="center"
                class-name="status-column-center"
              >
                <template #default="scope">
                  <el-tag
                    :type="getStatusType(scope.row.status)"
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
          <el-card v-for="(item, index) in tableEvents" :key="index">
            <div class="top-detail">
              <p class="recent">{{ item.recent }}</p>
            </div>
            <div class="bottom-detail">
              <el-tag :type="getStatusType(item.status)" disable-transitions>
                {{ item.status }}
              </el-tag>
            </div>
          </el-card>
        </div>
        <div v-if="item.i === 'usage-monitoring'" class="usage-monitoring">
          <p class="usage-header">Usage Monitoring</p>
          <div class="graph-all">
            <div class="graph-current">
              <p>Current Usage</p>
              <v-chart class="chart" :option="option" autoresize />
            </div>
            <div class="graph-bandwidth">
              <p>Bandwidth Usage</p>
              <v-chart class="chart" :option="optionbandwidth" autoresize />
            </div>
          </div>
        </div>
      </GridItem>
    </GridLayout>
  </div>
</template>

<script>
import { GridLayout, GridItem } from "grid-layout-plus";
import { use } from "echarts/core";
import { CanvasRenderer } from "echarts/renderers";
import { LineChart } from "echarts/charts";
import { GridComponent, TitleComponent,
  TooltipComponent,
  LegendComponent } from "echarts/components";
import VChart, { THEME_KEY } from "vue-echarts";
use([
  CanvasRenderer,
  LineChart,
  GridComponent,
  TitleComponent,
  TooltipComponent,
  LegendComponent
]);
export default {
  name: "Dashboard",
  data() {
    return {
      colNum: 8,
      currentBreakpoint: "lg",
      layout: {
        lg: [
          { x: 0, y: 0, w: 5, h: 2, i: "service-overview" },
          { x: 5, y: 0, w: 3, h: 2, i: "billing" },
          { x: 0, y: 2, w: 3, h: 3, i: "table-events" },
          { x: 3, y: 2, w: 5, h: 5, i: "usage-monitoring" },
        ],
        md: [
          { x: 0, y: 0, w: 5, h: 2, i: "service-overview" },
          { x: 5, y: 0, w: 3, h: 2, i: "billing" },
          { x: 0, y: 2, w: 3, h: 3, i: "table-events" },
          { x: 3, y: 2, w: 5, h: 5, i: "usage-monitoring" },
        ],
        sm: [
          { x: 0, y: 0, w: 2, h: 2, i: "service-overview" },
          { x: 2, y: 0, w: 2, h: 2, i: "billing" },
          { x: 0, y: 2, w: 2, h: 3, i: "table-events" },
          { x: 2, y: 2, w: 2, h: 5, i: "usage-monitoring" },
        ],
        xs: [
          { x: 0, y: 0, w: 2, h: 3, i: "service-overview" },
          { x: 0, y: 3, w: 2, h: 2, i: "billing" },
          { x: 0, y: 5, w: 2, h: 3, i: "table-events" },
          { x: 0, y: 8, w: 2, h: 5, i: "usage-monitoring" },
        ],
        xxs: [
          { x: 0, y: 0, w: 2, h: 3, i: "service-overview" },
          { x: 0, y: 3, w: 2, h: 2, i: "billing" },
          { x: 0, y: 5, w: 1, h: 3, i: "table-events" },
          { x: 0, y: 8, w: 1, h: 5, i: "usage-monitoring" },
        ],
      },
      currentRow: null,
      tableRack: [
        {
          rack: "A01",
          location: "Room XX",
          bandwidth: "xx.xx Mbps",
          current: "xx.xx KVA",
        },
        {
          rack: "B12",
          location: "Room XX",
          bandwidth: "xx.xx Mbps",
          current: "xx.xx KVA",
        },
        {
          rack: "C43",
          location: "Room XX",
          bandwidth: "xx.xx Mbps",
          current: "xx.xx KVA",
        },
        {
          rack: "D27",
          location: "Room XX",
          bandwidth: "xx.xx Gbps",
          current: "xx.xx KVA",
        },
        {
          rack: "D28",
          location: "Room XX",
          bandwidth: "xx.xx Gbps",
          current: "xx.xx KVA",
        },
      ],
      tableEvents: [
        {
          recent: "Change Bandwidth to xx Mbps",
          status: "Pending",
        },
        {
          recent: "Change Current Draw Cap to xx KVA",
          status: "In Progress",
        },
        {
          recent: "Change Current Draw Cap to xx KVA",
          status: "Not Approved",
        },
        {
          recent: "Change Bandwidth to xx Gbps",
          status: "Success",
        },
        {
          recent: "Change Bandwidth to xx Gbps",
          status: "Unsuccess",
        },
      ],
      option: {
        title:{
          text: "Current Draw Cap Usage Over 7 days",
          textStyle:this.chartTitle
        },
        xAxis: {
          type: "category",
          data: ['M', 'Tu', 'W', 'Th', 'F', 'Sa', 'Su']
        },
        yAxis: {
          type: "value"
        },
        series: [
          {
            data: [120, 200, 150, 80, 70, 110, 130],
            type: "line"
          }
        ]
      },
      optionbandwidth: {
        title:{
          text: "Bandwidth Usage Over 7 days",
          textStyle:this.chartTitle
        },
        xAxis: {
          type: "category",
          data: ['M', 'Tu', 'W', 'Th', 'F', 'Sa', 'Su']
        },
        yAxis: {
          type: "value"
        },
        series: [
          {
            data: [10, 15, 10, 8, 12, 7, 6],
            type: "line"
          }
        ]
      },
    };
  },
  components: {
    GridLayout,
    GridItem,
    VChart,
  },
  provide: {
    [THEME_KEY]: "dark",
  },
  computed: {
    getStatusType() {
      return (status) => {
        if (status === "Pending") {
          return "primary";
        } else if (status === "In Progress") {
          return "info";
        } else if (status === "Not Approved") {
          return "warning";
        } else if (status === "Success") {
          return "success";
        } else if (status === "Unsuccess") {
          return "danger";
        }
      };
    },
    currentLayout() {
      return this.layout[this.currentBreakpoint] || this.layout.lg;
    },
    chartTitle(){
      const width = window.innerWidth;
      if(width < 820){
        return {
          fontSize:26
        }
      }
      else if (width > 820 && width < 900){
        return {
          fontSize:8
        }
      }
      else if(width < 1200){
        return {
          fontSize:18
        }
      }
      else{
        return {
          fontSize:14
        }
      }
    }
  },
  methods: {
    handleCurrentChange(val) {
      this.currentRow = val;
    },
    tableRowClassName({ row }) {
      return row === this.currentRow ? "custom-current-row" : "";
    },
    goToNextPage() {
      this.$router.push({
        name: "BandwidthPackage", // ใช้ชื่อ route
        params: { id: this.currentRow.rack }, // ต้องตรงกับ :id ใน path
      });
    },
    onBreakpointChanged(newBreakpoint) {
      this.currentBreakpoint = newBreakpoint;
      console.log("Breakpoint changed to:", newBreakpoint);
      const colsMap = { lg: 8, md: 8, sm: 4, xs: 2, xxs: 1 };
      this.colNum = colsMap[newBreakpoint] || 8;
    },
  },
};
</script>

<style scoped>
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
}
.top-content {
  display: flex;
  gap: 140px; /* Adjust the gap between table and card */
  align-items: flex-start; /* Aligns items to the top */
}
.billing {
  width: 400px;
}
.service-overview {
  width: 650px;
}
.el-table {
  font-size: clamp(16px, 20px, 24px);
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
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
  max-width: 250px;
  height: 170px;
  text-align: left;
}
h1 {
  color: var(--foundationprimarynormal);
  font-size: clamp(32px, 5vw, 70px);
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
p {
  color: var(--foundationprimarydark-hover);
  font-size: clamp(16px, 20px, 24px);
  font-family: "Inter", Helvetica;
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
  color: white; /* สีตัวหนังสือ */
}
.el-tag {
  font-size: clamp(16px, 20px, 24px);
  height: 35px;
  border-radius: 20px;
  background-color: white;
  border: 1px solid var(--foundation-accentnormal);
  color: var(--foundationprimarydark-hover);
}
.el-tag--info {
  background-color: var(--foundation-quinarynormal);
}
.el-tag--success {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-senarylight-hover);
}
.el-tag--warning {
  background-color: var(--foundation-senarynormal);
}
.el-tag--danger {
  background-color: red;
  color: var(--foundation-senarylight-hover);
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
.graph-all{
  display: flex;
  flex-direction: row; /* สั่งให้เรียงในแนวนอน (ซ้ายไปขวา) */
  gap: 20px;
  width: 100%;
}
.graph-current,.graph-bandwidth {
  width: 50%;
}
.usage-header {
  width: 100%;
  text-align: center;
}

.chart{
  width:100%;
  height: 250px;
}
@media screen and (max-width: 1100px) {
  .dashboard-container {
    width: 95%;
    padding: 0 10px;
  }
}
@media screen and (max-width: 820px) {
  .el-table,
  p,
  .el-tag {
    font-size: 16px;
  }
  .graph-all{
    flex-direction: column;
    align-items: center;
  }
  .graph-current,.graph-bandwidth {
  width: 100%;
}
}
@media screen and (max-width: 480px) {
  .service-desktop,
  .event-desktop {
    display: none;
  }
  .service-mobile,
  .events-mobile {
    display: flex; /* <-- เปลี่ยนเป็น flex */
    flex-wrap: wrap; /* <-- เพิ่ม: เพื่อให้ขึ้นบรรทัดใหม่ได้ */
    gap: 10px; /* <-- เพิ่ม: เพื่อสร้างช่องไฟ 10px ทั้งแนวนอนและแนวตั้ง */
  }
  .service-overview-mobile,
  .all-event {
    width: 100%;
  }
  .el-card {
    --el-card-padding: 10px;

    height: 120px;
    width: 45%;
  }
  .top-content {
    display: flex;
    height: 40px;

    gap: 10px;
  }
  .bottom-detail {
    display: flex;
    justify-content: flex-end;
  }
  .current-rack,
  .bandwidth-rack {
    font-size: 12px;
  }
  
}
</style>
