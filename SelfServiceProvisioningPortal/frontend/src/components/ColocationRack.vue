<template>
  <div class="container">
    <h1 class="title">Colocation Management</h1>
    <div class="colocation-detail-section">
      <p class="detail-colocation">
        Select rack and click next to edit your package
      </p>
      <el-button
        class="filter-button"
        type="primary"
        @click="dialogVisible = true"
        ><span class="material-symbols-outlined filter-icon"> filter_alt </span>
        Filter</el-button
      >
    </div>
    <el-table
      :data="filteredTableRack"
      border
      style="width: clamp(65%, 80%, 950px)"
      :cell-style="cellStyle"
      :header-cell-style="{
        backgroundColor: 'var(--foundationprimarynormal)',
        color: 'var(--foundation-septenarylight-hover)',
        fontWeight: 'bold',
        textAlign: 'left',
        fontSize: '20px',
        height: '60px',
      }"
      :row-style="{ height: '50px' }"
      highlight-current-row
      @current-change="handleCurrentChange"
      :row-class-name="tableRowClassName"
    >
      <el-table-column prop="rack_package_.rack_.rack_name" label="Rack" />
      <el-table-column
        prop="rack_package_.rack_.room_.room_name"
        label="Location"
      />
      <el-table-column label="Current Package">
        <template #default="scope">
          {{
            showValue(
              scope.row.rack_package_.packages_?.value,
              scope.row.rack_package_.packages_?.service_type_.unit
            )
          }}
        </template>
      </el-table-column>
      <el-table-column prop="self_service_event_.status" label="Status" />
    </el-table>

    <div class="mobile-view">
      <el-card
        v-for="(item, index) in filteredTableRack"
        :key="index"
        class="card-mobile"
        @click="handleCurrentChange(item)"
        :class="{ 'custom-current-row': item === currentRow }"
      >
        <div class="top-detail">
          <h3 class="name-package">
            {{ item.rack_package_.rack_?.rack_name }}
          </h3>
          <p class="location-package">
            Room {{ item.rack_package_.rack_.room_?.room_name }}
          </p>
        </div>
        <div class="bottom-detail">
          <span class="current-package">
            {{
              showValue(
                item.rack_package_.packages_?.value,
                item.rack_package_.packages_?.service_type_.unit
              )
            }}
          </span>
          <el-tag
            :style="{ backgroundColor: getStatusBackgroundColor(item.self_service_event_?.status),color: getStatusColor(item.self_service_event_?.status) }"
            disable-transitions
          >
            {{ item.self_service_event_?.status }}
          </el-tag>
        </div>
      </el-card>
    </div>
    <div class="button-next">
      <el-button class="next-page" type="primary" @click="goToNextPage"
        >Next</el-button
      >
    </div>
    <el-dialog v-model="dialogVisible" title="Filter" width="400" draggable>
      <span>Please Select your filter options</span>
      <div class="filter-options" style="margin-top: 5%">
        <el-select
          v-model="selectLocationOptions"
          placeholder="Select"
          multiple
          style="width: 100%; margin-bottom: 5%"
        >
          <el-option
            v-for="(item, index) in setLocation"
            :key="index"
            :label="`Room ${item}`"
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
    <el-dialog v-model="dialogWarning" title="Warning" width="400" draggable>
      <span
        >You cannot change package while your request is still Pending or In
        Progress.</span
      >
      <p>Please wait until your current request is processed</p>
      <p>Or click "Cancel package change" to cancel your current request.</p>
      <template #footer>
        <div class="dialog-footer">
          <el-button
            class="cancel-button"
            type="default"
            @click="handleCancelInside"
          >
            Cancel package change
          </el-button>
          <el-button
            type="primary"
            @click="dialogWarning = false"
            class="other-button"
            >Close</el-button
          >
        </div>
      </template>
    </el-dialog>

    <el-dialog
      v-model="dialogCancel"
      title="Cancel Request"
      width="400"
      draggable
    >
      <span>Are you sure to cancel your current request?</span>
      <template #footer>
        <div class="dialog-footer">
          <el-button
            @click="dialogCancel = false"
            class="cancel-button"
            :disabled="isloading"
            >No</el-button
          >
          <el-button
            type="primary"
            @click="handleConfirmCancel"
            class="confirm-button"
            :loading="isloading"
          >
            Yes
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import axios from "axios";
import { ElNotification } from "element-plus";
import { useTaskStore } from "../Stores/TaskStore";
export default {
  name: "ColocationRack",
  data() {
    return {
      currentRow: null,
      dialogVisible: false,
      dialogWarning: false,
      dialogCancel: false,
      isloading: false,
      selectLocation: [],
      selectLocationOptions: [],
      selectStatus: [],
      selectStatusOptions: [],
      statusOptions: [
        "Pending",
        "Canceled",
        "In Progress",
        "Success",
        "Not Approved",
        "Unsuccess",
      ],
    };
  },
  setup() {
    const taskStore = useTaskStore();
    return { taskStore };
  },
  computed: {
    filteredTableRack() {
      if (this.selectLocation.length === 0 && this.selectStatus.length === 0) {
        return this.taskStore.tableRackCurrentDraw.data;
      } else if (this.selectLocation.length === 0) {
        return this.taskStore.tableRackCurrentDraw.data.filter((rack) =>
          this.selectStatus.includes(rack.self_service_event_?.status)
        );
      } else if (this.selectStatus.length === 0) {
        return this.taskStore.tableRackCurrentDraw.data.filter((rack) =>
          this.selectLocation.includes(rack.rack_package_.rack_.room_.room_name)
        );
      }
      return this.taskStore.tableRackCurrentDraw.data.filter(
        (rack) =>
          this.selectLocation.includes(
            rack.rack_package_.rack_.room_.room_name
          ) && this.selectStatus.includes(rack.self_service_event_?.status)
      );
    },
    setLocation() {
      return new Set(
        this.taskStore.tableRackCurrentDraw.data.map(
          (rack) => rack.rack_package_.rack_.room_.room_name
        )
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
    getStatusColor(){
      return (status) => {
        if (status === "Pending") {
          return "var(--foundationprimarydark-hover)"; // สีที่คุณกำหนด
        } 
        return "var(--foundation-senarylight-hover)"; // Default color (เดิมคือสีเทา)
      };
    },
  },
  methods: {
    cellStyle({ row }) {
      if (row === this.currentRow) {
        return {
          backgroundColor: "var(--foundation-quinarynormal)",
        };
      }
    },
    handleCurrentChange(val) {
      this.currentRow = val;
    },
    tableRowClassName({ row }) {
      return row === this.currentRow ? "custom-current-row" : "";
    },
    goToNextPage() {
      if (this.currentRow == null) {
        ElNotification({
          title: "Warning",
          message: "Please select a row before proceeding.",
          type: "warning",
        });
      }
      if (
        this.currentRow.self_service_event_?.status === "Pending" ||
        this.currentRow.self_service_event_?.status === "In Progress"
      ) {
        this.dialogWarning = true;
      } else {
        console.log(this.currentRow.rack_package_);
        this.$router.push({
          name: "ColocationPackage", // ใช้ชื่อ route
          params: { id: this.currentRow.rack_package_.rack_.rack_name }, // ต้องตรงกับ :id ใน path
          query: { status: this.currentRow.self_service_event_?.status },
        });
      }
    },
    handleCancelInside() {
      this.dialogWarning = false;
      this.dialogCancel = true;
    },
    handleConfirmCancel() {
      this.isloading = true;

      axios
        .post("http://localhost:5182/api/Rack/CancelChangePackage", null, {
          params: {
            rackName: this.currentRow.rack_package_.rack_.rack_name,
            serviceType: "Colocation",
          },
        })
        .then((response) => {
          this.dialogCancel = false;
          console.log("this is response from success request ", response.data);
          this.$router.push("/Management/Colocation");
          ElNotification({
            title: "Success",
            message: "Your request has been cancelled.",
            type: "success",
          });
        })
        .catch((error) => {
          console.error("Error cancelling request:", error);
          ElNotification({
            title: "Error",
            message: "Failed to cancel request.",
            type: "error",
          });
        })
        .finally(() => {
          this.isloading = false;
        });
    },
    handleConfirm() {
      this.dialogVisible = false;
      this.selectLocation = this.selectLocationOptions;
      this.selectStatus = this.selectStatusOptions;
      this.selectLocationOptions = [];
      this.selectStatusOptions = [];
    },
    handleCancel() {
      this.dialogVisible = false;
      this.selectLocationOptions = [];
      this.selectStatusOptions = [];
    },
    showValue(value, unit) {
      if (value == null || unit == null) {
        return "N/A";
      }
      return `${value} ${unit}`;
    },
  },
  created() {
    this.taskStore.fetchRack("Colocation");
  },
};
</script>

<style scoped>
.container {
  font-family: "Inter", Helvetica;
}
.el-table {
  margin-left: auto;
  margin-right: auto;
  font-size: 16px;
  border-radius: 10px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}
.el-card {
  display: none;
}
:deep(.el-table--border th.el-table__cell),
:deep(.el-table--border td.el-table__cell) {
  border-right: 1px solid var(--foundation-accentnormal);
  border-bottom: 1px solid var(--foundation-accentnormal);
}
h1 {
  width: clamp(65%, 80%, 950px);
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  color: var(--foundationprimarynormal);
  font-size: 32px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
.colocation-detail-section {
  width: clamp(65%, 80%, 950px);
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-left: auto;
  margin-right: auto;
}
.detail-colocation {
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}
.button-next {
  width: clamp(65%, 80%, 950px);
  margin-left: auto;
  margin-right: auto;

  display: flex;
  justify-content: flex-end;
}
.next-page {
  font-size: 16px;
  height: 35px;
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-septenarylight-hover);
  padding: clamp(10px, 1vw + 0.5rem, 20px);
  margin-top: 3%;
  border-radius: 5px;
}
.next-page:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundation-septenarylight-hover);
}
.next-page:active {
  background-color: var(
    --foundationsecondarynormal
  ); /* กลับเป็นสีปกติเมื่อกดเสร็จ */
  color: var(--foundation-septenarylight-hover);
}
.next-page:focus {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-septenarylight-hover);
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
}
.filter-button {
  border-color: var(--foundationsecondarynormal);
  color: var(--foundationsecondarynormal);
  background-color: white;
  border-radius: 5px;
}
.filter-icon {
  margin-right: 5%;
  font-size: 20px;
  color: var(--foundationsecondarynormal);
  font-variation-settings: "FILL" 1, "wght" 400, "GRAD" 0, "opsz" 40;
}
.confirm-button {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-septenarylight-hover);
  border-radius: 5px;
}
.cancel-button {
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
  border-radius: 5px;
}
@media screen and (max-width: 760px) {
  .el-table {
    display: none;
  }
  .mobile-view {
    width: clamp(65%, 80%, 950px);
    display: flex;
    flex-wrap: wrap;
    gap: 10px;
    margin-left: auto;
    margin-right: auto;
  }
  .el-card {
    display: block;
    width: 200px;
    font-size: 18px;
  }
  .el-card.custom-current-row {
    background-color: var(--foundation-quinarynormal) !important;
  }

  h1 {
    font-size: 28px;
  }
  .colocation-detail-section,
  h1,
  .mobile-view {
    width: 90%;
  }
  h3 {
    font-size: 24px;
  }
  .bottom-detail,
  .top-detail {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .el-tag {
    font-size: clamp(10px, 12px, 14px);
    border-radius: 20px;
    border: 1px solid var(--foundation-accentnormal);
    color: var(--foundation-senarylight-hover);
  }
}
@media screen and (max-width: 480px) {
  h1 {
    font-size: 24px;
  }
  h3 {
    font-size: 20px;
  }
  .el-card {
    width: 100%;
    font-size: 16px;
    --el-card-padding: 10px;
    padding-left: 10px;
    padding-right: 10px;
  }
  .colocation-detail-section {
    margin-bottom: 3%;
  }
  .colocation-detail-section .el-button {
    font-size: 12px;
  }
  .button-next {
    width: 90%;
  }
  .next-page {
    margin-top: 5%;
  }
}
</style>
