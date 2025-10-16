<template>
  <div>
  <h1>All Events</h1>
  <el-table :data="paginationData" border style="width: 950px" :cellStyle="cellStyle" 
  :header-cell-style="{
    backgroundColor: 'var(--foundationprimarynormal)',
    color: 'var(--foundationseptenarynormal)',
    fontWeight: 'bold',
    textAlign: 'left',
    fontSize: '24px',
    height: '80px'
  }"
  :row-style="{ height: '60px' }"
  highlight-current-row
  @current-change="handleCurrentChange"
    :row-class-name="tableRowClassName"
  >
    <el-table-column prop="details" label="Details" width="440" />
    <el-table-column prop="date" label="Date" width="340" />
    <el-table-column prop="status" label="Status" />
  </el-table>
  <el-pagination
    :page-size="pageSize"
    :pager-count="4"
    background layout="prev, pager, next"
    :total="tableData.length"
    @current-change="currentPage = $event"
  />
  </div>
</template>

<script>
export default {
  name: "Events",
  data() {
    return {
      currentRow: null,
      tableData: [
        {
          details: "Change Bandwidth to xx Mbps",
          date: "2023-10-01 10:00:00",
          status: "Pending",
        },
        {
          details: "Change Current Draw Cap to xx Mbps",
          date: "2023-10-02 11:00:00",
          status: "In Progress",
        },
        {
          details: "Change Current Draw Cap to xx Mbps",
          date: "2023-10-02 11:00:00",
          status: "Not Approved",
        },
        {
          details: "Change Bandwidth to xx Mbps",
          date: "2023-09-01 13:00:00",
          status: "Success",
        },
        {
          details: "Change Current Draw Cap to xx Mbps",
          date: "2023-10-02 11:00:00",
          status: "Unsuccess",
        },
        {
          details: "Change Bandwidth to xx Mbps",
          date: "2023-09-01 13:00:00",
          status: "Success",
        },
        {
          details: "Change Current Draw Cap to xx Mbps",
          date: "2023-10-02 11:00:00",
          status: "Not Approved",
        },
        {
          details: "Change Bandwidth to xx Mbps",
          date: "2023-09-01 13:00:00",
          status: "Success",
        },
        {
          details: "Change Bandwidth to xx Mbps",
          date: "2023-10-01 10:00:00",
          status: "Pending",
        },
        {
          details: "Change Current Draw Cap to xx Mbps",
          date: "2023-10-02 11:00:00",
          status: "Unsuccess",
        },
      ],
      pageSize:6,
      currentPage:1
    };
  },
  computed:{
    paginationData(){
      return this.tableData.slice((this.currentPage - 1) * this.pageSize, this.currentPage * this.pageSize);
    }
  },
  methods: {
    cellStyle({ row, column }) {
      if (column.property === "status") {
        if (row.status === "Pending") {
          return { backgroundColor: "#FFFFFF" };
        } else if (row.status === "In Progress") {
          return { backgroundColor: "var(--foundation-quinarynormal)" };
        } else if (row.status === "Not Approved") {
          return { backgroundColor: "var(--foundation-senarynormal)" };
        }
        else if (row.status === "Success") {
          return { backgroundColor: "var(--foundationsecondarynormal)" };
        }
        else if (row.status === "Unsuccess"){
          return { backgroundColor: "#F8D7DA"}
        }
      }
      return {};
    },
    handleCurrentChange(val) {
      this.currentRow = val;
    },
    tableRowClassName({ row }) {
      return row === this.currentRow ? "custom-current-row" : "";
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
h1{
  width: 950px;
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  color: var(--foundationprimarynormal);
  font-size: 70px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
.el-pagination{
  margin-top: 2%;
  width: 950px;
  margin-right: auto;
  margin-left: auto;
  display: flex;
  justify-content: flex-end;
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
  color: white; /* สีตัวหนังสือ */
}
</style>
