<template>
  <div class="container">
    <div class="event-header">
      <h1>All Events</h1>
      <el-button
        class="filter-button"
        type="primary"
        @click="dialogVisible = true"
        ><span class="material-symbols-outlined filter-icon"> filter_alt </span>
        Filter</el-button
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
        fontSize: '20px',
        height: '60px',
      }"
      :row-style="{ height: '60px' }"
      highlight-current-row
      @current-change="handleCurrentChange"
      :row-class-name="tableRowClassName"
      @sort-change="handleSortChange"
    >
      <el-table-column prop="rack_.rack_name" label="Rack" />
      <el-table-column label="Details">
        <template #default="scope">
          {{ formatEventDetail(scope.row) }}
        </template>
      </el-table-column>
      <el-table-column
        prop="timestamp"
        label="Date"
        sortable="custom"
        :formatter="formatTimestamp"
      />
      <el-table-column prop="status" label="Status" />
    </el-table>
    <el-card
      v-for="(item, index) in paginationData"
      :key="index"
      :class="{ 'custom-current-row': item === currentRow }"
      :id="`event-card-${item.id}`"
      @click="handleCurrentChange(item)"
    >
      <div class="top-detail">
        <h3>{{ item.rack_.rack_name }}</h3>
        <p class="details">
          {{ formatEventDetail(item) }}
        </p>
      </div>
      <div class="bottom-detail">
        <p class="date">{{ item.timestamp.toLocaleString("th-TH") }}</p>

        <el-tag
          :style="{
            backgroundColor: getStatusBackgroundColor(item.status),
            color: getStatusColor(item.status),
          }"
          disable-transitions
        >
          {{ item.status }}
        </el-tag>
      </div>
    </el-card>
    <el-pagination
      :page-size="pageSize"
      :pager-count="5"
      background
      layout="prev, pager, next"
      :total="filteredTableEvent.length"
      v-model:current-page="currentPage"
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
            :label="item.label"
            :value="item.value"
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
import axios from "axios";
import { useTaskStore } from "../Stores/TaskStore";
import { toValue } from "vue";
export default {
  name: "Events",
  data() {
    return {
      currentRow: null,
      dialogVisible: false,
      selectEventRow: null,
      selectDetail: [],
      selectDetailOptions: [],
      selectStatus: [],
      selectStatusOptions: [],
      detailOptions: [
        { label: "Bandwidth", value: "Bandwidth" },
        { label: "Current Draw Cap", value: "Colocation" },
      ],
      statusOptions: [
        "Pending",
        "Canceled",
        "Not Approved",
        "In Progress",
        "Success",
        "Unsuccess",
      ],
      pageSize: 6,
      currentPage: 1,
    };
  },
  setup() {
    const taskStore = useTaskStore();
    return { taskStore };
  },
  computed: {
    paginationData() {
      return this.filteredTableEvent.slice(
        (this.currentPage - 1) * this.pageSize,
        this.currentPage * this.pageSize
      );
    },
    filteredTableEvent() {
      if (this.selectDetail.length === 0 && this.selectStatus.length === 0) {
        return this.taskStore.tableEvent;
      } else if (this.selectDetail.length === 0) {
        return this.taskStore.tableEvent.filter((event) =>
          this.selectStatus.includes(event.status)
        );
      } else if (this.selectStatus.length === 0) {
        return this.taskStore.tableEvent.filter((event) =>
          this.selectDetail.includes(event.to_package_.service_type_.type_name)
        );
      }
      return this.taskStore.tableEvent.filter(
        (event) =>
          this.selectDetail.includes(
            event.to_package_.service_type_.type_name
          ) && this.selectStatus.includes(event.status)
      );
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
    idtoWatch() {
      return this.taskStore.selectEventRow;
    },
  },
  methods: {
    formatEventDetail(item) {
      const typeVame = item.to_package_?.service_type_?.type_name;
      const toValue = item.to_package_?.value;
      const unit = item.to_package_?.service_type_?.unit;
      if (item.from_package_ == null) {
        return `Change ${typeVame} to ${toValue} ${unit}`;
      } else {
        const fromValue = item.from_package_?.value;
        return `Change ${typeVame} From ${fromValue} ${item.from_package_?.service_type_?.unit} To ${toValue} ${unit}`;
      }
    },
    cellStyle({ row, column }) {
      if (row === this.currentRow) {
        return {
          backgroundColor: "var(--foundation-quinarynormal)",
        };
      }
      if (column.property === "status") {
        if (row.status === "Pending") {
          return {
            backgroundColor: "#ffc425",
            color: "var(--foundationprimarydark-hover)",
          };
        } else if (row.status === "Canceled") {
          return {
            backgroundColor: "#a200ff",
            color: "var(--foundation-senarylight-hover)",
          };
        } else if (row.status === "In Progress") {
          return {
            backgroundColor: "#00aedb",
            color: "var(--foundation-senarylight-hover)",
          };
        } else if (row.status === "Not Approved") {
          return {
            backgroundColor: "#f47835",
            color: "var(--foundation-senarylight-hover)",
          };
        } else if (row.status === "Success") {
          return {
            backgroundColor: "#8ec127",
            color: "var(--foundation-senarylight-hover)",
          };
        } else if (row.status === "Unsuccess") {
          return {
            backgroundColor: "#d41243",
            color: "var(--foundation-senarylight-hover)",
          };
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
    formatTimestamp(row, column, cellValue, index) {
      if (!cellValue) return "";
      // cellValue คือ Date object
      const options = {
        year: "numeric",
        month: "short",
        day: "numeric",
        hour: "numeric",
        minute: "numeric",
        hour12: false,
      };

      // 3. แปลงเป็น String ไทย (พ.ศ.) เพื่อ "แสดงผล"
      return cellValue.toLocaleString("th-TH", options);
      // ผลลัพธ์: "5/11/2568, 22:46:38" (หรือใกล้เคียง)
    },
    handleSortChange({ prop, order }) {
      const sortBy = prop;
      const sortOrder = order;
      this.taskStore.fetchData(sortBy, sortOrder);
    },
    // ใน Events.vue -> methods

    findAndHighlight(id) {
      // 1. หา Index จากข้อมูล (Logic นี้ทำงานได้แม้ DOM ยังไม่มา)
      const targetIndex = this.filteredTableEvent.findIndex(
        (event) => event.id === id
      );

      if (targetIndex === -1) return;

      // 2. คำนวณหน้า (Page)
      const targetPage = Math.floor(targetIndex / this.pageSize) + 1;
      this.currentPage = targetPage;
      this.currentRow = this.filteredTableEvent[targetIndex];

      // 3. สั่ง Scroll (ต้องรอ DOM)
      // แก้ตรงนี้: ใช้ setTimeout แทน nextTick เพื่อรอให้ el-table เรนเดอร์เสร็จชัวร์ๆ
      setTimeout(() => {
        const rowElement = this.$el.querySelector(".custom-current-row");

        if (rowElement) {
          rowElement.scrollIntoView({ behavior: "smooth", block: "center" });
        } else {
          // Fallback สำหรับ Mobile Card View
          const cardElement = this.$el.querySelector(`#event-card-${id}`);
          if (cardElement) {
            cardElement.scrollIntoView({ behavior: "smooth", block: "center" });
          }
        }
      }, 100); // รอ 100ms (เพียงพอสำหรับตาเปล่าและ DOM)
    },
  },
  watch: {
    idtoWatch(newVal) {
      this.selectEventRow = newVal;
      if (this.selectEventRow) {
        this.findAndHighlight(this.selectEventRow);
        this.taskStore.selectEventRow = null;
      }
    },
  },
  async created() {
    // 1. ดึงข้อมูลจาก Server ให้เสร็จก่อน
    await this.taskStore.fetchData("timestamp", "descending");

    // 2. เช็คว่ามี ID ที่ต้อง Highlight ค้างอยู่ใน Store ไหม
    const targetId = this.taskStore.selectEventRow;

    if (targetId) {
      // ใช้ setTimeout แทน $nextTick
      // หน่วงเวลา 300ms เพื่อรอให้ el-table สร้าง <tr> เสร็จชัวร์ๆ
      setTimeout(() => {
        console.log("Start highlighting for ID:", targetId); // เช็ค log ดูว่าเข้ามาทำไหม
        this.findAndHighlight(targetId);

        // เคลียร์ค่าทิ้ง
        this.taskStore.selectEventRow = null;
      }, 100);
    }
  },
};
</script>

<style scoped>
.container {
  font-family: "Inter", Helvetica;
}
.el-table {
  border-radius: 10px;
  margin-left: auto;
  margin-right: auto;
  font-size: 16px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}
:deep(.el-table--border th.el-table__cell),
:deep(.el-table--border td.el-table__cell) {
  border-right: 1px solid var(--foundation-accentnormal);
  border-bottom: 1px solid var(--foundation-accentnormal);
}
.event-header {
  width: 90%;
  margin-left: auto;
  margin-right: auto;
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.filter-button {
  border-color: var(--foundationsecondarynormal);
  color: var(--foundationsecondarynormal);
  background-color: white;
  width: 70px;
  border-radius: 5px;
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
  font-size: 32px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
.el-pagination {
  margin-top: 2%;
  width: 90%;
  margin-right: auto;
  margin-left: auto;
  display: flex;
  justify-content: flex-end;
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
  color: white; /* สีตัวหนังสือ */
}
.el-card.custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
}
.el-card {
  display: none;
}
.filter-icon {
  margin-right: 5%;
  font-size: 20px;
  color: var(--foundationsecondarynormal);
  font-variation-settings: "FILL" 1, "wght" 400, "GRAD" 0, "opsz" 40;
}
@media screen and (max-width: 480px) {
  .el-table {
    display: none;
  }
  h1 {
    font-size: 24px;
  }
  .event-header {
    width: 75%;
  }
  .filter-button {
    width: 65px;
  }
  .filter-icon {
    font-size: 16px;
  }
  .el-button {
    font-size: 12px;
  }
  .el-card {
    --el-card-padding: 2px;
    padding-left: 15px;
    width: 70%;
    margin-bottom: 2%;
    margin-left: auto;
    margin-right: auto;
    display: flex;
    color: var(--foundationprimarynormal);
    font-family: "Inter", Helvetica;
  }
  :deep(.el-card__body) {
    width: 97%;
  }
  .top-detail,
  .bottom-detail {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 0px;
    margin-top: 0px;
  }
  h3 {
    font-size: 15px;
  }
  .details {
    font-size: 12px;
    text-align: right;
    margin-left: 15px;
  }
  .date {
    font-size: 10px;
  }
  .el-pagination {
    width: 75%;
    --el-pagination-font-size: 12px;
    --el-pagination-button-width: 26px;
    --el-pagination-button-height: 32px;
  }

  .el-card .el-tag {
    font-size: clamp(10px, 10px, 14px);
    border-radius: 20px;
    border: 1px solid var(--foundation-accentnormal);
  }
}
</style>
