<template>
  <div class="container">
    <div class="event-header">
      <h1>All Events</h1>
      <el-button
        class="filter-button"
        type="primary"
        @click="dialogVisible = true"
        ><span class="material-symbols-outlined filter-icon"> filter_alt </span> Filter</el-button
      >
    </div>
    <el-table
      :data="paginationData"
      border
      style="width: 90%"
      :cellStyle="cellStyle"
      :header-cell-style="{
        backgroundColor: 'var(--foundationprimarynormal)',
        color: 'var(--foundationseptenarynormal)',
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
      <el-table-column prop="details" label="Details" />
      <el-table-column prop="date" label="Date" sortable />
      <el-table-column prop="status" label="Status" />
    </el-table>
    <el-card v-for="(item, index) in paginationData" :key="index">
      <div class="top-detail">
        <h3>{{ item.details }}</h3>
        <p class="date">{{ item.date }}</p>
      </div>
      <div class="bottom-detail">
        <el-tag :type="getStatusType(item.status)" disable-transitions>
          {{ item.status }}
        </el-tag>
      </div>
    </el-card>
    <el-pagination
      :page-size="pageSize"
      :pager-count="4"
      background
      layout="prev, pager, next"
      :total="tableData.length"
      @current-change="currentPage = $event"
    />
    <el-dialog v-model="dialogVisible" title="Filter" draggable width="400">
      <span>Please Select your filter options</span>
      <div class="filter-options" style="margin-top: 5%">
        <el-select
          v-model="selectDetailOptions"
          placeholder="Select"
          multiple
          style="width: 100%; margin-bottom: 5%"
        >
          <el-option
            v-for="(item, index) in detailOptions"
            :key="index"
            :label="item"
            :value="item"
          />
        </el-select>
        <el-select
          v-model="selectStatusOptions"
          placeholder="Select"
          multiple
          style="width: 100%"
        >
          <el-option
            v-for="(item, index) in statusOptions"
            :key="index"
            :label="item"
            :value="item"
          />
        </el-select>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="handleCancel" class="cancel-button"
            >Cancel</el-button
          >
          <el-button
            type="primary"
            @click="handleConfirm"
            class="confirm-button"
          >
            Confirm
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script>
export default {
  name: "Events",
  data() {
    return {
      currentRow: null,
      dialogVisible: false,
      selectDetail: [],
      selectDetailOptions: [],
      selectStatus: [],
      selectStatusOptions: [],
      detailOptions:[
        "Bandwidth",
        "Current Draw Cap",
      ],
      statusOptions: [
        "Pending",
        "In Progress",
        "Success",
        "Not Approved",
        "Unsuccess",
      ],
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
      pageSize: 6,
      currentPage: 1,
    };
  },
  computed: {
    paginationData() {
      return this.filteredTableEvent.slice(
        (this.currentPage - 1) * this.pageSize,
        this.currentPage * this.pageSize
      );
    },
    filteredTableEvent(){
      if (this.selectDetail.length === 0 && this.selectStatus.length === 0) {
        return this.tableData
      }
      else if (this.selectDetail.length === 0){
        return this.tableData.filter((event)=> this.selectStatus.includes(event.status))
      }
      else if (this.selectStatus.length ===0){
        return this.tableData.filter((event)=> event.details.includes(this.selectDetail))
      }
      return this.tableData.filter(
        (event)=>
          event.details.includes(this.selectDetail) &&
          this.selectStatus.includes(event.status)
      )
    },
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
        } else if (row.status === "Success") {
          return { backgroundColor: "var(--foundationsecondarynormal)" };
        } else if (row.status === "Unsuccess") {
          return { backgroundColor: "#F8D7DA" };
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
    handleConfirm() {
      this.dialogVisible = false;
      this.selectDetail = this.selectDetailOptions;
      this.selectStatus = this.selectStatusOptions;
      this.selectDetailOptions = [];
      this.selectStatusOptions = [];
    },
    handleCancel() {
      this.dialogVisible = false;
      this.selectDetailOptions = [];
      this.selectStatusOptions = [];
    },
  },
};
</script>

<style scoped>
.container{
  font-family: "Inter", Helvetica;
}
.el-table {
  margin-top: 2%;
  margin-left: auto;
  margin-right: auto;
  font-size: 20px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
  --el-table-border-color: var(--foundation-accentnormal);
}
.event-header {
  width: 90%;
  margin-left: auto;
  margin-right: auto;
  display: flex;
  justify-content: space-between ;
  align-items: center;
}
.filter-button {
  border-color: var(--foundationsecondarynormal);
  color: var(--foundationsecondarynormal);
  background-color: white;
}
.confirm-button {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-septenarylight-hover);
}
.cancel-button {
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
}
h1 {
  margin-top: 3%;
  color: var(--foundationprimarynormal);
  font-size: 70px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
.el-pagination {
  margin-top: 2%;
  width: 80%;
  margin-right: auto;
  margin-left: auto;
  display: flex;
  justify-content: flex-end;
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
  color: white; /* สีตัวหนังสือ */
}
.el-card {
  display: none;
}
.filter-icon{
  margin-right: 5%;
  color: var(--foundationsecondarynormal);
  font-variation-settings:
  'FILL' 1,
  'wght' 400,
  'GRAD' 0,
  'opsz' 40;
}
@media screen and (max-width: 480px) {
  .el-table {
    display: none;
  }
  h1{
    font-size: 50px;
  }
  .el-card {
    --el-card-padding: 15px;
    width: 80%;
    height: 130px;
    margin-bottom: 3%;
    margin-left: auto;
    margin-right: auto;
    display: flex;
    color: var(--foundationprimarynormal);
    font-family: "Inter", Helvetica;
  }
  .top-detail {
    display: flex;
    gap: 20%;
  }
  .bottom-detail {
    display: flex;
    justify-content: flex-end;
  }
  h3 {
    font-size: 18px;
  }
  .date {
    font-size: 14px;
  }

  .el-tag {
    font-size: clamp(10px, 12px, 14px);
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
}
</style>
