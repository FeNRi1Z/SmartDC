<template>
    <div>
  <h1>Bandwidth Management</h1>
  <p class="current-package">Current Package</p>
  <div class="card-container">
    <el-card class="card-current-package" v-if="package">
      <div class="card-value"><h2>{{package.packages_?.value}} {{ package.packages_?.service_type_.unit}}</h2></div>
      <div class="card-detail"></div>
        <h4>{{ package.packages_?.package_name }}</h4>
        <div class="card-price"><h3>{{ package.packages_?.price}} </h3><span>Bath/Month</span></div>
        <p>{{ package.packages_?.package_details }}</p>
        
    </el-card>
  </div>
   <p class="select">Select</p>
  <div class="card-container select-section">
    <el-card
      v-for="(item, index) in filteredPackages"
      :key="index"
      class="box-card"
      @click="handleCardClick(item)"
      :class="{ 'selected-card': selectPackage === item }"
    >
      <div class="card-value-list"><h2>{{item.value}} {{ item.service_type_.unit}}</h2></div>
        <h4>{{ item.package_name }}</h4>
        <div class="card-price"><h3>{{ item.price}} </h3><span>Bath/Month</span></div>
        <p>{{ item.package_details }}</p>
    </el-card>
    <div class="all-button">
        <el-button
          class="cancel-button"
          type="default"
          @click="handleCancel">
          Cancel
        </el-button>
        <el-button
          class="confirm-button"
          type="primary"
          @click="handleCheck"
          >Confirm</el-button
        >
      </div>
  </div>
  <el-dialog v-model="dialogVisible" title="Confirmation" width="400" draggable>
    <span
        >Do you sure to change your package to {{ selectPackage.value }}
        {{ selectPackage.service_type_.unit }} Price: {{ selectPackage.price }} Baht/Month?</span
      >
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="dialogVisible = false" class="cancel-button" :disabled="isloading">Cancel</el-button>
        <el-button type="primary" @click="handleConfirm" class="confirm-button" :loading="isloading">
          Confirm
        </el-button>
      </div>
    </template>
  </el-dialog>
  <el-dialog v-model="dialogWarning" title="Warning" width="400" draggable>
    <span>You cannot change package while your request is still Pending or In Progress.</span>
    <p>Please wait until your current request is processed</p>
    <p>Or click "Select other rack" to return to Bandwidth Management page</p>
    <template #footer>
      <div class="dialog-footer">
        <el-button  @click="dialogWarning = false">
          Close
        </el-button>
        <el-button type="primary" @click="$router.back()">Select other rack</el-button>
      </div>
    </template>
  </el-dialog>
   <el-dialog v-model="dialogCancel" title="Cancel Request" width="400" draggable>
      <span>Are you sure to cancel your current request?</span>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="dialogCancel = false" class="cancel-button" :disabled="isloading">No</el-button>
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
    <el-dialog v-model="warningRefusetCancel" title="Warning" width="400" draggable>
      <span>You cannot cancel request while your request is In Progress or other status except Pending.</span>
      <p>Please wait until your current request is processed</p>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="warningRefusetCancel = false">
            Close
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import axios from "axios";
import { ElNotification } from 'element-plus'
export default {
  name: "BandwidthPackage",
  data() {
    return {
      currentPackages: [],
      selectPackage: null,
      dialogVisible: false,
      dialogWarning: false,
      dialogCancel: false,
      warningRefusetCancel: false,
      package:{},
      isloading: false,
    };
  },
  props: {
    id: {
      type: String,
      required: true,
    },
    status: {
      type: String,
      required: true,
    },

  },
  computed: {
    filteredPackages(){
      if(!this.package || !this.package.packages_)
    {
      return this.currentPackages;
    }
      return this.currentPackages.filter(pkg => pkg.package_name !== this.package.packages_.package_name);
    }
  },
  methods:{
    handleCardClick(item){
        this.selectPackage = item;
    },
    handleCheck(){
      if(this.status === "Pending" || this.status === "InProgress"){
        this.dialogWarning = true;
      }
      else{
        this.dialogVisible = true;
      }
    },
    handleCancel() {
      if (this.status === "Pending") {
        this.dialogCancel = true;
      } else {
        this.warningRefusetCancel = true;
      }
    },
    handleConfirmCancel(){
      this.isloading = true;
      
      axios.post("http://localhost:5182/api/Rack/CancelChangePackage", null, {
        params: {
          rackName: this.id,
          serviceType: "Bandwidth",
        },
      })
      .then((response) => {
        this.dialogCancel = false;
        console.log("this is response from success request ", response.data);
        this.$router.push("/Management/Bandwidth");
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
      }
      ).finally(() => {
        this.isloading = false;
       });
    },
    handleConfirm() {
      this.isloading = true;
      
      axios
      .post("http://localhost:5182/api/Rack/ChangePackage",
      null,
      {
        params:{
          rackName: this.id,
          newPackageName: this.selectPackage.package_name,
          serviceType: "Bandwidth"
        }
      }
       ).then((response)=>{
        this.dialogVisible = false;
        console.log(response.data);
        this.$router.push('/Management/Bandwidth')
        ElNotification({
        title: "Success",
        message: "We have received your request. Please wait for approval.",
        type: "success",
      });
       })
       .catch(error => {
        // เพิ่ม .catch เพื่อดู error ใน console ด้วยก็ดีครับ
        console.error("Error changing package:", error);
        ElNotification({
          title: "Error",
          message: "Failed to change package.",
          type: "error",
        });
      }
       ).finally(() => {
        this.isloading = false;
       });
      
      
    },
  },
  beforeCreate(){
    axios.get("http://localhost:5182/api/Package/GetAllServicePackages")
    .then((response)=>{
      console.log(response.data);
      this.currentPackages = response.data.data.bandwidth_package;
    })
  },
  created(){
    axios.get("http://localhost:5182/api/Rack/GetPackageByRackName",
      {
        params: {
          rackName: this.id,
          serviceType: "Bandwidth"
        }
      }
    ).then((response)=>{
      this.package = response.data.data;
    })
  }
};
</script>

<style scoped>
.card-container {
  display: flex;
  flex-wrap: wrap;
  margin-left: auto;
  margin-right: auto;
  width: 90%;
}

.card-current-package{
    background-color: var(--foundation-quinarynormal);
    border-color: var(--foundation-accentnormal);
    width: 300px;
    font-size: 16px;
    font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
  --el-card-padding: 10px;
  border-radius: 10px;
  text-align: center;
}
.el-card h4, .el-card h3{
  margin-top: 10px;
  margin-bottom: 5px;
}
.el-card p{
  margin-top: 5px;
  margin-bottom: 5px;
}
.el-card h2{
  margin-top: 5px;
  margin-bottom: 0px;
  width: 35%;
  font-size: 24px;
  margin-left: auto;
  margin-right: auto;
  text-align: center;
}
.card-value-list h2 {
  font-size: 20px;
  width: 55%;
  margin-left: auto;
  margin-right: auto;
}
.box-card {
    border-color: var(--foundation-accentnormal);
  width: 240px;
  font-size: 14px;
  margin-right: 5%;
  --el-card-padding: 10px;
  margin-top: 20px;
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
  border-radius: 10px;
  text-align: center;
}

.selected-card{
    background-color: var(--foundation-quinarynormal);
    border-color: var(--foundation-accentnormal);
}
h1 {
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  width: 90%;
  font-size: 32px;
  font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
}
.el-dialog{
  font-family: "Inter", Helvetica;

}
.current-package, .select {
  margin-left: auto;
  margin-right: auto;
  width: 90%;
  height: 20px;
  font-size: clamp(14px,16px,18px);
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
}
.current-package{
  margin-bottom: 2%;
}
.select{
  margin-top: 2%;
}
.all-button {
  width: 90%;
  margin-top: 3%;
  display: flex;
  justify-content: flex-end;
}
.confirm-button, .cancel-button {
  font-size: 16px;
  width: 80px;
  height: 40px;
  border-radius: 5px;
}
.confirm-button{
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-septenarylight-hover);
}
.cancel-button{
  border-color: var(--foundationsecondarynormal);
  color: var(--foundationsecondarynormal);
  background-color: white;
}
.confirm-button:hover{
  background-color: var(--foundationprimarynormal);
  color: var(--foundation-septenarylight-hover);
}
.card-price{
  display: flex;
  align-items: baseline;
  gap: 5px;
  justify-content: center;
}
.card-value{
  justify-content: center;
  width: 100%;
}
@media screen and (max-width: 760px){
  h1{
    font-size: 24px;
    width: 90%;
  }
 
  .current-package{
   font-size: 14px;
   width: 90%;
  }
  .card-container{
    width: 90%;
  }
  .select{
    width: 90%;
  }
  .box-card{
    width: 150px;
    margin-right: 3%;
  }
  p{
    font-size: 14px;
  }
  .el-card h2{
    width: 70%;
  }
  .el-card p{
  margin-top: 5px;
  margin-bottom: 5px;
}
}
@media screen and (max-width: 480px) {
  h1 {
    font-size: 20px;
  }
  .el-card h4{
    font-size: 16px;
  }
  .select{
    margin-top: 5%;
    margin-bottom: 0px;
  }
  p {
    font-size: 12px;
  }
  .card-current-package{
    width: 100%;
    text-align: center;
  }
  .box-card{
    width: 46%;
    margin-right: 3%;
    text-align: center;
    padding-left: 0px;
    margin-top: 15px;
  }
  .box-card h2{
    font-size: 16px !important;
  }
  .box-card h4{
    font-size: 14px;
  }
  .el-card h2{
    font-size: 18px;
    text-align: center;
  }
  .card-price{
    justify-content: center;
  }
  .all-button {
    width: 95%;
  }
  
}
</style>
