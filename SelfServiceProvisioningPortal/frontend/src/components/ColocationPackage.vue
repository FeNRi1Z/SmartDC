<template>
  <div class="container">
    <h1>Colocation Management</h1>
    <p class="current-draw-cap">Current Draw Cap</p>
    <p class="current-package">Current Package</p>
    <div class="card-container">
      <el-card class="card-current-package" v-if="package">
        <p>{{package.packages_.value}} {{ package.packages_.service_type_.unit}}</p>
        <p>{{ package.packages_.price}} Baht/Month</p>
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
        <p>{{ item.value }} {{ item.service_type_.unit }}</p>
        <p>{{ item.price }} Baht/Month</p>
      </el-card>
      <el-button
        class="confirm-button"
        type="primary"
        @click="handleCheck"
        >Confirm</el-button
      >
    </div>
    <el-dialog
      v-model="dialogVisible"
      title="Confirmation"
      width="500"
      draggable
    >
      <span
        >Do you sure to change your package to {{ selectPackage.value }}
        {{ selectPackage.service_type_.unit }} Price: {{ selectPackage.price }} Baht/Month?</span
      >
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="dialogVisible = false">Cancel</el-button>
          <el-button type="primary" @click="handleConfirm"> Confirm </el-button>
        </div>
      </template>
    </el-dialog>
    <el-dialog v-model="dialogWarning" title="Warning" width="600" draggable>
    <span>You cannot change package while your request is still Pending or In Progress.</span>
    <p>Please wait until your current request is processed</p>
    <p>Or click "Select other rack" to return to Colocation Management page</p>
    <template #footer>
      <div class="dialog-footer">
        <el-button  @click="dialogWarning = false">
          Close
        </el-button>
        <el-button type="primary" @click="$router.back()">Select other rack</el-button>
      </div>
    </template>
  </el-dialog>
  </div>
</template>

<script>
import axios from "axios";
import { ElNotification } from "element-plus";
export default {
  name: "ColocationPackage",
  data() {
    return {
      currentPackages: [],
      selectPackage: null,
      dialogVisible: false,
      dialogWarning: false,
      package:{}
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
  methods: {
    handleCheck() {
      if (this.status === "Pending" || this.status === "In Progress") {
        this.dialogWarning = true;
      } else {
        this.dialogVisible = true;
      }
    },
    handleCardClick(item) {
      this.selectPackage = item;
    },
    handleConfirm() {
      this.dialogVisible = false;
      axios
      .post("http://localhost:5181/api/Rack/ChangePackage",
      null,
      {
        params:{
          rackName: this.id,
          newPackageName: this.selectPackage.package_name,
          serviceType: "Colocation"
        }
      }
       ).then((response)=>{
        console.log("this is response from success request ",response.data);
        this.$router.push('/Management/Colocation')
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
      });
      
    },
  },
  beforeCreate(){
    axios.get("http://localhost:5181/api/Package/GetAllServicePackages")
    .then((response)=>{
      this.currentPackages = response.data.data.filter(pkg => pkg.service_type_.type_name === "Colocation")
    })
  },
  created(){
    axios.get("http://localhost:5181/api/Rack/GetPackageByRackName",
      {
        params: {
          rackName: this.id,
          serviceType: "Colocation"
        }
      }
    ).then((response)=>{
      this.package = response.data.data;
    })
  }
};
</script>

<style scoped>
.container{
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
}
.card-container {
  display: flex;
  flex-wrap: wrap;
  margin-left: auto;
  margin-right: auto;
  width: 80%;
}

.card-current-package {
  background-color: var(--foundation-quinarynormal);
  border-color: var(--foundation-accentnormal);
  width: 350px;
  font-size: 26px;
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
}
.box-card {
  border-color: var(--foundation-accentnormal);
  width: 250px;
  font-size: clamp(20px, 24px, 26px);
  margin-right: 5%;
  margin-top: 20px;
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
}

.selected-card {
  background-color: var(--foundation-quinarynormal);
  border-color: var(--foundation-accentnormal);
}
h1 {
  margin-left: auto;
  margin-right: auto;
  width: 80%;
  font-size: clamp(50px, 5.5vw, 70px);
  font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
}
.current-package,
.current-draw-cap,
.select {
  margin-left: auto;
  margin-right: auto;
  width: 80%;
  height: 20px;
  font-size: clamp(20px, 24px, 26px);
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
}
.current-draw-cap {
  font-size: clamp(24px, 26px, 28px);
  margin-bottom: 3%;
}
.confirm-button {
  font-size: 20px;
  width: 12%;
  height: 40px;
  margin-top: 5%;
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-septenarylight-hover);
  margin-left: 82%;
}
.confirm-button:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundation-septenarylight-hover);
}
@media screen and (max-width: 760px) {
  h1 {
    font-size: 30px;
  }
  .current-draw-cap {
    font-size: clamp(1.5rem, 1.6rem, 1.7rem);
  }
  .current-package {
    font-size: clamp(1.2rem, 1.3rem, 1.4rem);
  }
  .card-current-package {
    width: 250px;
  }
  .box-card {
    width: clamp(180px, 200px, 230px);
  }
  p {
    font-size: clamp(1.2rem, 1.3rem, 1.4rem);
  }

  .confirm-button {
    font-size: 16px;
  }
}
</style>
