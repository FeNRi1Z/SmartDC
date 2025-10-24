<template>
  <el-form label-position="top" :inline="true">
    <h1>Manage Alert</h1>
    <el-form-item
      label="Select email to receive notifications"
      label-position="top"
    >
      <div class="select-item">
        <el-select
          v-model="emailSelect"
          placeholder="Select"
          popper-class="custom-select-dropdown"
        >
          <el-option
            v-for="item in options"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          >
            <span>{{ item.label }}</span>
            <el-icon
              class="delete-icon"
              @click="
                this.dialogVisibledelete = true;
                emailSelect = item.value;
              "
              ><CloseBold
            /></el-icon>
          </el-option>
        </el-select>
      </div>
      <el-button
        type="primary"
        class="save-button"
        @click.stop="dialogVisiblesave = true"
        >Save</el-button
      >
    </el-form-item>
    <el-form-item label="Add new email" class="add-email">
      <el-input
        v-model="newEmail"
        placeholder="XXX@gmail.com"
        type="text"
      ></el-input>
      <el-button type="primary" @click="addEmail" class="add-email-button"
        >Add</el-button
      >
    </el-form-item>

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
      <span>Do you sure to delete {{ emailSelect }} ?</span>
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
import { ElNotification } from "element-plus";
export default {
  name: "ManageAlert",
  data() {
    return {
      emailSelect: "",
      options: [{ value: "ddd@gmail.com", label: "ddd@gmail.com" }],
      newEmail: "",
      dialogVisiblesave: false,
      dialogVisibledelete: false,
    };
  },
  methods: {
    addEmail() {
      if (
        this.newEmail &&
        !this.options.find((option) => option.value === this.newEmail)
      ) {
        this.options.push({ value: this.newEmail, label: this.newEmail });
        alert("Add New Email Success");
        this.newEmail = "";
      }
    },
    handleConfirm() {
      this.dialogVisiblesave = false;
      ElNotification({
        title: "Success",
        message: "Your Email to receive notifications has been changed.",
        type: "success",
      });
    },
    handledelete() {
      this.options = this.options.filter((option) => option.value !== this.emailSelect);
      this.emailSelect = "";
      this.dialogVisibledelete = false;
      ElNotification({
        title: "Success",
        message: "The email has been deleted.",
        type: "success",
      });
    },
  },
};
</script>

<style scoped>

:deep(.el-form-item__label) {
  margin-left: auto;
  margin-right: auto;
  width: 100%;
  font-size: clamp(26px,30px,32px);
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}

.el-form {
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  width: 90%;
  font-family: "Inter", Helvetica;
}
.el-form-item {
  width: 80%;
  height: 200px;
}
.select-item {
  width: 100%;
}
h1 {

  width:100%;
  font-size: 60px;
  font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;

}

.el-select {
  margin-top: 3%;
  height: 60px;
  font-size: 20px;
}
.el-input {
  margin-top: 3%;
  width: 80%;
  height: 60px;
  font-size: 20px;
}
:deep(.el-select__wrapper) {
  font-size: 20px;
  height: 60px;
}

.add-email-button,
.save-button {
  border-radius: 10px;

  font-size: 20px;
  font-family: "Inter", Helvetica;
}
.add-email-button {
  margin-top: 3%;
  margin-left: 5%;
  width: 15%;
  height: 40px;
  font-size: 24px;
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
  margin-top: 3%;
  width: 15%;
  height: 40px;
  font-size: 24px;
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
}
.save-button:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundationseptenarynormal);
}
@media screen and (max-width:760px) {
  h1{
    font-size: 40px;
  }
  :deep(.el-form-item__label){
    font-size: 20px;
  }
  .save-button,.add-email-button{
    font-size: 18px;
  }

}
@media screen  and (min-width:1100px){

  .el-form-item {
  width: 45%;
  height: 180px;
}
.el-input {
  width: 60%;
}
.el-select{
  width: 80%;
}
 .add-email-button,.save-button{
  width: 120px;
 }
}
</style>
<style>
.custom-select-dropdown .el-select-dropdown__item {
  font-size: 24px !important;
  height: 60px !important;
  line-height: 60px !important;
  padding: 0 20px !important;
  display: flex;
  justify-content: space-between; /* นี่คือตัวที่ผลักไอคอนไปด้านขวา */
  align-items: center;
}
.custom-select-dropdown {
  font-size: 24px !important;
}
</style>
