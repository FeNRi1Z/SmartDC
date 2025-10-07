<template>
  <h1>All Events</h1>
  <el-table :data="tableData" border style="width: 950px" :cellStyle="cellStyle" 
  :header-cell-style="{
    backgroundColor: 'var(--foundationprimarynormal)',
    color: 'var(--foundationseptenarynormal)',
    fontWeight: 'bold',
    textAlign: 'left',
    fontSize: '24px',
    height: '80px'
  }"
  :row-style="{ height: '60px' }"
  >
    <el-table-column prop="details" label="Details" width="440" />
    <el-table-column prop="date" label="Date" width="340" />
    <el-table-column prop="status" label="Status" />
  </el-table>
  <el-pagination
    :page-size="6"
    :pager-count="4"
    background layout="prev, pager, next"
    :total="60"
  />
</template>

<script>
export default {
  name: "Events",
  data() {
    return {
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
        }
      ],
    };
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
      }
      return {};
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

</style>
