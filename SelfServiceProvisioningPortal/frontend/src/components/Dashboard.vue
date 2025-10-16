<template>
  <div class="dashboard-container">
    <h1>Dashboard</h1>
    <GridLayout
    :layout="layout"
    :col-num="8"
    :row-height="150"
    :static ="true"
    :is-draggable="false"
    :is-resizable="false" 
    >
    <GridItem :x="0" :y="0" :w="5" :h="2" i="'service-overview'">

        <p>Service Overview</p>
        <el-scrollbar height="220px">
          <el-table
            :data="tableRack"
            border
            style="width: 650px"
            :header-cell-style="{
              backgroundColor: 'var(--foundationprimarynormal)',
              color: 'var(--foundation-septenarylight-hover)',
              fontWeight: 'bold',
              textAlign: 'left',
              fontSize: '20px',
              height: '80px',
            }"
            :row-style="{ height: '40px' }"
            highlight-current-row
            @current-change="handleCurrentChange"
            :row-class-name="tableRowClassName"
          >
            <el-table-column prop="rack" label="Rack" width="100" />
            <el-table-column prop="location" label="Location" width="170" />
            <el-table-column prop="bandwidth" label="Bandwidth" width="180" />
            <el-table-column prop="current" label="Current Draw Cap" />
          </el-table>
        </el-scrollbar>

      </GridItem>
      <GridItem  :x="6" :y="0" :w="2" :h="2" i="'billing'">

        <p>Billing</p>
        <el-card class="card-current-package">
          <p>Current Bill</p>
          <p>XX.XX</p>
          <p>due: 15/12/2025</p>
        </el-card>

    </GridItem>

      <GridItem  :x="0" :y="2" :w="4" :h="3" i="'table-events'">

        <p>All Events</p>
        <el-scrollbar height="310px">
          <el-table
            :data="tableEvents"
            border
            style="width: 520px"

            :header-cell-style="{
              backgroundColor: 'var(--foundationprimarynormal)',
              color: 'var(--foundation-septenarylight-hover)',
              fontWeight: 'bold',
              textAlign: 'left',
              fontSize: '20px',
              height: '80px',
            }"
            :row-style="{ height: '40px' }"
            highlight-current-row
            @current-change="handleCurrentChange"
            :row-class-name="tableRowClassName"
          >
            <el-table-column prop="recent" label="Recent Events" width="350" />
            <el-table-column prop="status" label="Status"  align="center" class-name="status-column-center">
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
      </GridItem>
      <GridItem  :x="5" :y="2" :w="3" :h="3" i="'usage-monitoring'">

        <p class="usage-header">Usage Monitoring</p>
        <div class="graph-all">
          <div class="graph-current">
            <p>Current Usage</p>
          </div>
          <div class="graph-bandwidth">
            <p>Bandwidth Usage</p>
          </div>
        </div>

      </GridItem> 
    </GridLayout>
  </div>
</template>

<script>
import { GridLayout, GridItem } from 'vue3-grid-layout'
export default {
  name: "Dashboard",
  data() {
    return {
      layout:[
        {x: 0, y: 0, w: 5, h: 2, i: 'service-overview'},
        {x: 6, y: 0, w: 2, h: 2, i: 'billing'},
        {x: 0, y: 2, w: 4, h: 3, i: 'table-events'},
        {x: 5, y: 2, w: 3, h: 3, i: 'usage-monitoring'}
      ],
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
    };
  },
  components: {
    GridLayout,
    GridItem
  },
  computed:{
    getStatusType(){
      return (status) =>{
        if (status === "Pending"){
          return "primary"
        }
        else if (status === "In Progress"){
          return "info"
        }
        else if (status === "Not Approved"){
          return "warning"
        }
        else if (status === "Success"){
          return "success"
        }
        else if (status === "Unsuccess"){
          return "danger"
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
  },
};
</script>

<style scoped>
.dashboard-container {
  width: 1150px;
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
  font-size: 20px;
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
.el-card{
  width: 250px;
  height: 170px;
  text-align: left;
}
h1 {
  color: var(--foundationprimarynormal);
  font-size: 70px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
p {
  color: var(--foundationprimarydark-hover);
  font-size: 20px;
  font-family: "Inter", Helvetica;
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
  color: white; /* สีตัวหนังสือ */
}
.el-tag{
  font-size: 20px;
  height: 35px;
  border-radius: 20px;
  background-color: white;
  border: 1px solid var(--foundation-accentnormal);
  color: var(--foundationprimarydark-hover);
}
.el-tag--info {
  background-color: var(--foundation-quinarynormal);

}
.el-tag--success{
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-senarylight-hover);
}
.el-tag--warning{
  background-color: var(--foundation-senarynormal);

}
.el-tag--danger{
  background-color: red;
  color: var(--foundation-senarylight-hover);

}
:deep(.el-table th.status-column-center .cell) {
  text-align: center !important;
}
.bottom-content,.graph-all {
  display: flex;
  gap: 30px; /* Adjust the gap between table and card */
  align-items: flex-start; /* Aligns items to the top */
}
.usage-monitoring {

  width: 400px;
  margin-left: auto;
  margin-right: auto;
}
.usage-header{
  width: 400px;
  text-align: center;
}
.Grid-layout{
  width:1150px; 
  margin-left:auto; 
  margin-right:auto;
  gap:50px;
}
</style>
