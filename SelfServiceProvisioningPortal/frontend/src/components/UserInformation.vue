<template>
  <el-form ref="userFormRef" :model="formData" :inline="true" label-position="top" :rules="rules">
    <div class="header">
      <h1>User Information</h1>
      <p>Update your personal details below</p>
    </div>
    <div class="form-container">
    <el-form-item label="First Name" label-position="top" prop="first_name">
      <el-input v-model="formData.first_name" type="text"></el-input>
    </el-form-item>
    <el-form-item label="Last Name" label-position="top" prop="last_name">
      <el-input v-model="formData.last_name" type="text"></el-input>
    </el-form-item>
    <el-form-item label="Phone Number" label-position="top" prop="phone">
      <el-input v-model="formData.phone" type="tel"></el-input>
    </el-form-item>
    <el-form-item label="Email" label-position="top" prop="email">
      <el-input v-model="formData.email" type="email"></el-input>
    </el-form-item>
    <el-form-item label="Address" label-position="top" prop="address">
      <el-input v-model="formData.address"></el-input>
    </el-form-item>
    <el-form-item label="Postal Code" label-position="top" prop="post_code">
      <el-input v-model="formData.post_code"></el-input>
    </el-form-item>
    <el-form-item class="actions">
      <el-button @click="Cancel" type="danger" class="cancel">Cancel</el-button>
      <el-button type="primary" @click="Save" class="save">Save</el-button>
    </el-form-item>
    </div>

    <el-dialog
      v-model="dialogVisible"
      title="Confirmation"
      width="500"
      draggable
    >
      <span>Do you sure to change your information?</span>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="dialogVisible = false" class="cancel-button">Cancel</el-button>
          <el-button type="primary" @click="handleConfirm" class="confirm-button"> Confirm </el-button>
        </div>
      </template>
    </el-dialog>
  </el-form>
</template>

<script>
import axios from "axios";
import { ElNotification } from "element-plus";

export default {
  name: "UserInformation",
  data() {
    return {
      formData: {},
      SaveData: {},
      dialogVisible: false,
      rules: {
        first_name: [
          {
            required: true,
            message: "First Name is required",
            trigger: "change",
            type: "string",
          },
        ],
        last_name: [
          {
            required: true,
            message: "Last Name is required",
            trigger: "change",
            type: "string",
          },
        ],
        phone: [
          {
            required: true,
            message: "Phone Number is required",
            trigger: "change",
            type: "string",
          },
        ],
        email: [
          {
            required: true,
            message: "Email is required",
            trigger: "change",
            type: "email",
          },
        ],
        address: [
          {
            required: true,
            message: "Address is required",
            trigger: "change",
            type: "string",
          },
        ],
        post_code: [
          {
            required: true,
            message: "Postal Code is required",
            trigger: "change",
            type: "string",
          },
        ],
      },
    };
  },
  methods: {
    async Save() {
      try{
        await this.$refs.userFormRef.validate();
        const currentDataString = JSON.stringify(this.formData);
        const savedDataString = JSON.stringify(this.SaveData);
        if(currentDataString === savedDataString){
          this.dialogVisible = false;
          ElNotification({
            title: "Info",
            message: "No changes detected.",
            type: "info",
          });
          return;
        }
        else{
        this.dialogVisible = true;
        }
      }catch(error){
        console.error("Validation failed:",error)
        ElNotification({
          title: "Error",
          message: "Please correct the errors in the form before saving.",
          type: "error",
        })
      }
    },
    Cancel() {
      this.formData = JSON.parse(JSON.stringify(this.SaveData));
      ElNotification({
        title: "Error",
        message: "Your Changes have been discarded.",
        type: "error",
      });
    },
    handleConfirm() {
      this.dialogVisible = false;
      axios
        .post("http://localhost:5182/api/User/SaveUserData", {
          first_name: this.formData.first_name,
          last_name: this.formData.last_name,
          phone: this.formData.phone,
          email: this.formData.email,
          address: this.formData.address,
          post_code: this.formData.post_code,
        })
        .then((response) => {
          this.SaveData = JSON.parse(JSON.stringify(this.formData));
          console.log(response.data);
          ElNotification({
            title: "Success",
            message: "Your User Information has been updated.",
            type: "success",
          });
        })
        .catch((error) => {
          console.error(error);
          ElNotification({
            title: "Error",
            message: "Your User Information could not be updated.",
            type: "error",
          });
        });
    },
  },
  async created() {
    const response = await axios.get(
      "http://localhost:5182/api/User/GetCurrentUser"
    );
    this.formData = response.data.data;
    this.SaveData = JSON.parse(JSON.stringify(response.data.data));
  },
};
</script>

<style scoped>
.header {
  width: 90%;
  margin-left: auto;
  margin-right: auto;
}
.form-container{
  width:90%;
  background-color: white;
  display: flex;
  flex-wrap: wrap;
  box-shadow: var(--foundation-senarynormal-active) 0px 4px 12px;
  border-radius: 10px;
}
h1 {
  font-size: clamp(28px, 32px, 34px);
  font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
}

:deep(.el-form-item__label) {
  font-size: 18px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}
.el-form {
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
  justify-content: center;
  width: 90%;
  margin-left: auto;
  margin-right: auto;
  margin-top: 2%;
}
.el-form-item {
  width: 43%;
  margin-top: 2%;
  margin-left: 2%;
}
.el-input {
  margin-top: 2%;
  height: 40px;
  font-size: 14px;
}
:deep(.el-input__wrapper) {
  background-color: var(--foundationseptenarynormal);
}
.actions {
  width: 200px;
  margin-left: auto;
  margin-right: 3%;
}
.cancel,.cancel-button {
  background-color: white;
  border-color: var(--foundationsecondarynormal);
  color: var(--foundationsecondarynormal);
  border-radius: 5px;
}
.cancel:hover,.cancel-button:hover {
  background-color: var(--foundationseptenarynormal);
  color: var(--foundationsecondarynormal);
}
.save,.confirm-button {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
  border-radius: 5px;
}
.save:hover,.confirm-button:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundationseptenarynormal);
}
@media screen and (max-width: 760px) {

  .el-form-item {
    width: 90%;
    margin-top: 3%;
    margin-bottom: 12px;
  }
  :deep(.el-form-item__label) {
  font-size: 14px;
  margin-bottom: 2px;
  }
  .el-input {
  height: 35px;
  font-size: 12px;
}
  .actions {
    width: 200px;
    margin-left: auto;
    margin-top: 3%;
  }
}
@media screen and (max-width: 480px) {
  h1{
    font-size: 24px;
    margin-left: 0%;
  }
  .el-form-item{
    margin-top: 3%;
    margin-left: 5%;
  }
  .header p{
    font-size: 14px;
  }
  .actions{
    width: 170px;
    margin-left: auto;
  }
}
</style>
