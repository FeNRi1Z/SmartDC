<template>
  <el-form label-position="top" :inline="true">
    <h1>Manage Alert</h1>
    <el-form-item
      label="Select email to receive notifications"
      label-position="top"
    >
      <el-select v-model="emailSelect" placeholder="Select" size="large">
        <el-option
          v-for="item in options"
          :key="item.value"
          :label="item.label"
          :value="item.value"
        >
        </el-option>
      </el-select>
      <el-button type="primary" class="save-button" @click="dialogVisible = true"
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

<el-dialog v-model="dialogVisible" title="Confirmation" width="500" draggable>
    <span>Do you sure to change email to receive notifications?</span>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="dialogVisible = false">Cancel</el-button>
        <el-button type="primary" @click="handleConfirm">
          Confirm
        </el-button>
      </div>
    </template>
  </el-dialog>

  </el-form>
</template>

<script>
import { ElNotification } from 'element-plus'
export default {
  name: "ManageAlert",
  data() {
    return {
      emailSelect: "",
      options: [{ value: "ddd@gmail.com", label: "ddd@gmail.com" }],
      newEmail: "",
      dialogVisible: false,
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
    handleConfirm(){
        this.dialogVisible = false;
        ElNotification({
        title: 'Success',
        message: 'Your Email to receive notifications has been changed.',
        type: 'success',
      })
  }
    
  },
};
</script>

<style scoped>
:deep(.el-form-item__label) {
  font-size: 20px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}

.el-form {
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  width: 800px;
  font-family: "Inter", Helvetica;
}
.el-form-item {
  width: 350px;
  height: 150px;
}
h1 {
  width: 800px;
  font-size: 60px;
  font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
  margin-bottom: 10%;
}
.el-input,
.el-select {
  margin-top: 3%;
  width: 300px;
  font-size: 14px;
  height: 40px;

}

:deep(.el-select__caret) {
  line-height: 40px;
}
.add-email-button {
  border-radius: 10px;
  margin-top: 10%;
  margin-left: 65%;
  background-color: var(--foundationseptenarynormal);
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
  font-family: "Inter", Helvetica;
  font-size: 20px;
}
.add-email-button:hover {
  background-color: white;
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
}

.save-button {
  margin-top:10% ;
  margin-left: 63%;
  font-size: 20px;
  border-radius: 10px;
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
}
.save-button:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundationseptenarynormal);
}
</style>
