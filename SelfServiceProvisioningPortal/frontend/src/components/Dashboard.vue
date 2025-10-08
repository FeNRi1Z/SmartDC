<template>
  <div class="dashboard-container">
    <h1>Dashboard</h1>
    <div class="main-content">
      <div class="service-overview">
        <p>Service Overview</p>
        <el-table
          :data="tableRack"
          border
          style="width: 650px"
          :cellStyle="cellStyle"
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
      </div>
      <div class="billing">
        <p>Billing</p>
        <el-card class="card-current-package">
          <p>Current Bill</p>
          <p>XX.XX</p>
          <p>due: 15/12/2025</p>
        </el-card>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: "Dashboard",
  data() {
    return {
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
    };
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
.main-content {
  display: flex;
  gap: 30px; /* Adjust the gap between table and card */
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
</style>
