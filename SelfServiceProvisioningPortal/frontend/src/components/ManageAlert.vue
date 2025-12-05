<template>
  <el-form
    label-position="top"
    :inline="true"
    :rules="rules"
    ref="EmailFormRef"
    :model="formEmail"
  >
    <div class="form-header">
      <h1>Manage Alert</h1>
      <p>Manage email address for receiving notifications</p>
    </div>
    <div class="select-email-container">
      <h3>Set Notification Recipient</h3>
      <p class="detail-inside">
        Select the primary email address to receive all systems alerts
      </p>
      <el-form-item
        label="Primary Email"
        label-position="top"
        prop="emailSelect"
      >
        <el-select
          v-model="formEmail.emailSelect"
          placeholder="Select"
          popper-class="custom-select-dropdown"
          label-position="top"
        >
          <el-option
            v-for="(item, index) in emailData"
            :key="item.index"
            :label="item.email"
            :value="item.email"
          >
            <span>{{ item.email }}</span>
            <el-icon
              class="delete-icon"
              @click="
                emailSelect = item.email;
                this.dialogVisibledelete = true;
              "
              ><CloseBold
            /></el-icon>
          </el-option>
        </el-select>
        <el-button type="primary" class="save-button" @click="Save"
          >Save</el-button
        >
      </el-form-item>
    </div>
    <div class="add-email-container">
      <h3>Add New Email Address</h3>
      <p class="detail-inside">
        Add a new email address to the list of available recipients
      </p>
      <el-form-item label="New Email Address" class="add-email" prop="newEmail">
        <el-input
          v-model="formEmail.newEmail"
          placeholder="XXX@gmail.com"
          type="text"
        ></el-input>
        <el-button type="primary" @click="addEmail" class="add-email-button"
          >Add</el-button
        >
      </el-form-item>
    </div>
    <el-dialog
      v-model="dialogVisiblesave"
      title="Confirmation"
      width="500"
      draggable
    >
      <span>Do you sure to change email to receive notifications?</span>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="dialogVisiblesave = false">Cancel</el-button>
          <el-button type="primary" @click="handleConfirm"> Confirm </el-button>
        </div>
      </template>
    </el-dialog>

    <el-dialog
      v-model="dialogVisibledelete"
      title="Confirmation"
      width="500"
      draggable
    >
      <span>Do you sure to delete {{ formEmail.emailSelect }} ?</span>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="dialogVisibledelete = false">Cancel</el-button>
          <el-button type="primary" @click="handledelete"> Confirm </el-button>
        </div>
      </template>
    </el-dialog>
  </el-form>
</template>

<script>
import axios from "axios";
import { ElNotification } from "element-plus";
import { useTaskStore } from "../Stores/TaskStore";
export default {
  name: "ManageAlert",
  setup() {
    const taskstore = useTaskStore();
    return { taskstore };
  },
  data() {
    return {
      formEmail: {
        emailSelect: "",
        newEmail: "",
      },
      emailData: [],
      connection: null,
      emailHandler: null,
      dialogVisiblesave: false,
      dialogVisibledelete: false,
      rules: {
        emailSelect: [
          {
            required: true,
            message: "Please select an email",
            trigger: "change",
          },
        ],
        newEmail: [
          {
            required: true,
            message: "Please input an email",
            trigger: "change",
          },
        ],
      },
    };
  },

  methods: {
    async Save() {
      try {
        await this.$refs.EmailFormRef.validateField("emailSelect");
        console.log("Validation passed");
        this.dialogVisiblesave = true;
      } catch (error) {
        console.error("Validation failed:", error);
        ElNotification({
          title: "Error",
          message: error.emailSelect[0].message,
          type: "error",
        });
      }
    },
    async addEmail() {
      try {
        await this.$refs.EmailFormRef.validateField("newEmail");
        axios
          .post("http://localhost:5181/api/User/AddClientEmail", null, {
            params: {
              newClientEmail: this.formEmail.newEmail,
            },
          })
          .then((response) => {
            console.log(response.data);
            this.formEmail.newEmail = "";
            ElNotification({
              title: "Success",
              message: "New email has been added.",
              type: "success",
            });
          });
      } catch (error) {
        console.error("Validation failed:", error);
        ElNotification({
          title: "Error",
          message: error.newEmail[0].message,
          type: "error",
        });
      }
    },
    async handleConfirm() {
      try {
        const response = await axios.post(
          "http://localhost:5181/api/User/AddSelectedClientEmail",
          null,
          {
            params: {
              selectedEmail: this.formEmail.emailSelect,
            },
          }
        );
        console.log(response.data);
        this.formEmail.emailSelect = "";
        this.dialogVisiblesave = false;
        ElNotification({
          title: "Success",
          message: "Your Email to receive notifications has been changed.",
          type: "success",
        });
      } catch (error) {
        console.error(error);
        this.dialogVisiblesave = false;
      }
    },
    async handledelete() {
      try {
        const response = await axios.delete(
          "http://localhost:5181/api/User/DeleteClientEmail",
          {
            params: {
              clientEmail: this.formEmail.emailSelect,
            },
          }
        );
        console.log(response.data);
        this.formEmail.emailSelect = "";
        this.dialogVisibledelete = false;
        ElNotification({
          title: "Success",
          message: "The email has been deleted.",
          type: "success",
        });
        this.fetchData();
      } catch (error) {
        console.error(error);
        this.dialogVisibledelete = false;
      }
    },
    async fetchData() {
      const response = await axios.get(
        "http://localhost:5181/api/User/GetClientEmails"
      );
      this.emailData = response.data.data;
    },
  },
  watch: {
    "taskstore.connection": {
      handler(newConnection) {
        if (newConnection) {
          this.connection = newConnection;
          this.emailHandler = (email) => {
            this.emailData.push({ email: email });
          };
          this.connection.on("ReceiveEmail", this.emailHandler);
          console.log("ReceiveEmail started");
        } else {
          console.log("No connection found");
        }
      },
      immediate: true,
    },
  },
  async created() {
    await this.fetchData();
    this.connection = this.taskstore.connection;
  },
  beforeUnmount() {
    if (this.connection && this.emailHandler) {
      this.connection.off("ReceiveEmail", this.emailHandler);
      console.log("ReceiveEmail stopped");
    }
  },
};
</script>

<style scoped>
:deep(.el-form-item__label) {
  width: 100%;
  margin-left: 3%;
  font-size: clamp(14px, 16px, 18px);
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
  font-weight: bold;
}

.el-form {
  margin-left: auto;
  margin-right: auto;
  margin-top: 2%;
  width: 80%;
  font-family: "Inter", Helvetica;
}
.select-email-container,
.add-email-container {
  width: 100%;
  background-color: white;
  border-radius: 10px;
  margin-bottom: 2%;
  box-shadow: var(--foundation-senarynormal-active) 0px 4px 12px;
}
:deep(.el-form-item__content) {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.select-item {
  width: 100%;
}
.form-header {
  width: 100%;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
}
h1 {
  width: 100%;
  font-size: 32px;
  font-weight: bold;
}
h3 {
  margin-left: 3%;
  font-size: 24px;
  font-weight: bold;
  color: var(--foundationprimarynormal);
}
.detail-inside {
  margin-left: 3%;
  font-size: 16px;
  color: var(--foundationprimarydark-hover);
}
.el-select {
  font-size: 16px;
  margin-left: 3%;
  width: 80%;
}
.el-input {
  margin-left: 3%;
  width: 80%;
  height: 40px;
  font-size: 14px;
}
:deep(.el-select__wrapper),
:deep(.el-input__wrapper) {
  background-color: var(--foundationseptenarynormal);
  font-size: 14px;
  height: 40px;
}

.add-email-button,
.save-button {
  margin-right: 2%;
  border-radius: 5px;
  font-size: 16px;
  font-family: "Inter", Helvetica;
  width: 12%;
  height: 40px;
}
.add-email-button {
  background-color: var(--foundationseptenarynormal);
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
}
.add-email-button:hover {
  background-color: white;
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
}

.save-button {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
}
.save-button:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundationseptenarynormal);
}
@media screen and (max-width: 760px) {
  h1 {
    font-size: 28px;
  }
}
@media screen and (max-width: 480px) {
  .el-form {
    width: 85%;
  }
  h1 {
    font-size: 24px;
  }
  p,
  .detail-inside {
    font-size: 12px;
  }
  h3 {
    font-size: 16px;
  }
  .el-form-item {
    margin-right: 12px;
  }
  :deep(.el-form-item__label) {
    font-size: 12px;
  }
  .el-input {
    height: 30px;
  }
  :deep(.el-select__wrapper),
  :deep(.el-input__wrapper) {
    font-size: 12px;
    height: 30px;
  }
  .add-email-button,
  .save-button {
    font-size: 12px;
    width: 40px;
    height: 30px;
    margin-right: 0%;
  }
  .select-email-container,
.add-email-container {
    margin-bottom: 5%;
  }
}
</style>
<style>
.custom-select-dropdown .el-select-dropdown__item {
  font-size: 16px !important;
  height: 40px !important;
  line-height: 40px !important;
  padding: 0 20px !important;
  display: flex;
  justify-content: space-between; /* นี่คือตัวที่ผลักไอคอนไปด้านขวา */
  align-items: center;
}
.custom-select-dropdown {
  font-size: 24px !important;
}
</style>
