<template>
  
  <el-form
    :model="formData"
    :inline="true"
    label-position="top"
  >
  <h1>User Information</h1>
    <el-form-item label="First Name" label-position="top">
      <el-input v-model="formData.firstName" type="text"></el-input>
    </el-form-item>
    <el-form-item label="Last Name" label-position="top">
      <el-input v-model="formData.lastName" type="text"></el-input>
    </el-form-item>
    <el-form-item label="Phone Number" label-position="top">
      <el-input v-model="formData.phoneNumber" type="tel"></el-input>
    </el-form-item>
    <el-form-item label="Email" label-position="top">
      <el-input v-model="formData.email" type="email"></el-input>
    </el-form-item>
    <el-form-item label="Address" label-position="top">
      <el-input v-model="formData.address"></el-input>
    </el-form-item>
    <el-form-item label="Postal Code" label-position="top">
      <el-input v-model="formData.postalCode"></el-input>
    </el-form-item>
    <el-form-item class="actions">
      <el-button @click="Cancel" type="danger" class="cancel">Cancel</el-button>
      <el-button type="primary" @click="Save" class="save">Save</el-button>
    </el-form-item>

    <el-dialog v-model="dialogVisible" title="Confirmation" width="500" draggable>
    <span>Do you sure to change your information?</span>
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
  name: "UserInformation",
  data() {
    return {
      formData: {
        firstName: "",
        lastName: "",
        phoneNumber: "",
        email: "",
        address: "",
        postalCode: "",
      },
      SaveData: {
        firstName: "",
        lastName: "",
        phoneNumber: "",
        email: "",
        address: "",
        postalCode: "",
      },
      dialogVisible: false,
    };
  },
  methods: {
    Save() {
      this.SaveData = JSON.parse(JSON.stringify(this.formData));
      this.dialogVisible = true;
    },
    Cancel() {
      this.formData = JSON.parse(JSON.stringify(this.SaveData));
      ElNotification({
        title: 'Error',
        message: 'Your Changes have been discarded.',
        type: 'error',
      })
    },
    handleConfirm(){
        this.dialogVisible = false;
        ElNotification({
        title: 'Success',
        message: 'Your User Information has been updated.',
        type: 'success',
      })
  }
  },
};
</script>

<style scoped>
h1{
    width: 100%;
    font-size: clamp(45px,48px,52px);
    font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
  margin-left: 5%;
}


:deep(.el-form-item__label) {
  font-size: 24px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}
.el-form {
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
  justify-content: center;
  width: 80%;
  margin-left: auto;
  margin-right: auto;
  margin-top: 5%;
}
.el-form-item {
  margin-top: 5%;
  width: 40%;
  height: 50px;
}
.el-input {
  margin-top: 2%;
  height: 50px;
  font-size: 18px;
}
.actions {
  width: 200px;
  margin-left: auto;
  margin-right: 5%;
}
.cancel {
  background-color: var(--foundationseptenarynormal);
  border-color: var(--foundationsecondarynormal);
  color: var(--foundationsecondarynormal);
}
.cancel:hover {
  background-color: white;
  color: var(--foundationsecondarynormal);
}
.save {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
}
.save:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundationseptenarynormal);
}
@media screen and (max-width:760px) {
  .el-form-item {
  margin-top: 5%;
  margin-bottom: 5%;
  width: 80%;
  height: 50px;
}
.actions {
  width: 200px;
  margin-left: auto;
  margin-right: 3%;
  margin-top: 8%;
}
}
</style>
