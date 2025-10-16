<template>
  <div>
    <h1>Bandwidth Management</h1>
    <p>Select rack and click next to edit your package</p>
    <el-table
      :data="tableRack"
      border
      style="width: clamp(65%, 70%, 950px)"
      :header-cell-style="{
        backgroundColor: 'var(--foundationprimarynormal)',
        color: 'var(--foundation-septenarylight-hover)',
        fontWeight: 'bold',
        textAlign: 'left',
        fontSize: '24px',
        height: '80px',
      }"
      :row-style="{ height: '60px' }"
      highlight-current-row
      @current-change="handleCurrentChange"
      :row-class-name="tableRowClassName"
    >
      <el-table-column prop="rack" label="Rack" />
      <el-table-column prop="location" label="Location" />
      <el-table-column prop="bandwidth" label="Bandwidth" />
      <el-table-column prop="status" label="Status" />
    </el-table>
    <el-button class="next-page" type="primary" @click="goToNextPage"
      >Next</el-button
    >
  </div>
</template>

<script>
export default {
  name: "BandwidthRack",
  data() {
    return {
      currentRow: null,
      tableRack: [
        {
          rack: "A01",
          location: "Room XX",
          bandwidth: "xx.xx Mbps",
          status: "Pending"
        },
        {
          rack: "B12",
          location: "Room XX",
          bandwidth: "xx.xx Mbps",
          status: "In Progress"
        },
        {
          rack: "C43",
          location: "Room XX",
          bandwidth: "xx.xx Mbps",
          status: "Success"
        },
        {
          rack: "D27",
          location: "Room XX",
          bandwidth: "xx.xx Gbps",
          status: "Not Approved"
        },
        {
          rack: "D28",
          location: "Room XX",
          bandwidth: "xx.xx Gbps",
          status: "Unsuccess"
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
.el-table {
  margin-top: 2%;
  margin-left: auto;
  margin-right: auto;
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
  width: 950px;
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  color: var(--foundationprimarynormal);
  font-size: 70px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
p {
  width: 950px;
  margin-left: auto;
  margin-right: auto;
  color: var(--foundationprimarydark-hover);
  font-size: 20px;
  font-family: "Inter", Helvetica;
}
.next-page {
  font-size: 24px;
  width: 80px;
  height: 40px;
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-septenarylight-hover);
  margin-left: 73%;
  margin-top: 3%;
}
.next-page:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundation-septenarylight-hover);
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
  color: white; /* สีตัวหนังสือ */
}
</style>
