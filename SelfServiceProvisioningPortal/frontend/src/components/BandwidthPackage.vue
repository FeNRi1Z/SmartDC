<template>
    <div>
  <h1>Bandwidth Management</h1>
  <p class="current-package">Current Package</p>
  <div class="card-container">
    <el-card class="card-current-package">

      <p>1 Mbps</p>
      <p>xx.xx THB/Month</p>
    </el-card>
  </div>
  <div class="card-container select-section">
    <p class="select">Select</p>
    <el-card
      v-for="(item, index) in currentPackages"
      :key="index"
      class="box-card"
      @click="handleCardClick(item)"
      :class="{ 'selected-card': selectPackage === item }"
    >
      <p>{{ item.value }} {{ item.type }}</p>
      <p>{{ item.price }}</p>
    </el-card>
    <el-button class="confirm-button" type="primary" @click="dialogVisible = true">Confirm</el-button>
  </div>
  <el-dialog v-model="dialogVisible" title="Confirmation" width="500" draggable>
    <span>Do you sure to change your package to {{ selectPackage.value }} {{ selectPackage.type }} Price: {{ selectPackage.price }}?</span>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="dialogVisible = false">Cancel</el-button>
        <el-button type="primary" @click="handleConfirm">
          Confirm
        </el-button>
      </div>
    </template>
  </el-dialog>
  </div>
</template>

<script>
import { ElNotification } from 'element-plus'
export default {
  name: "BandwidthPackage",
  data() {
    return {
      currentPackages: [
        { value: 10, type: "Mbps", price: "xx.xx THB/Month" },
        { value: 50, type: "Mbps", price: "xx.xx THB/Month" },
        { value: 100, type: "Mbps", price: "xx.xx THB/Month" },
        { value: 300, type: "Mbps", price: "xx.xx THB/Month" },
        { value: 500, type: "Gbps", price: "xx.xx THB/Month" },
        { value: 1, type: "Gbps", price: "xx.xx THB/Month" },
        { value: 10, type: "Gbps", price: "xx.xx THB/Month" },
        { value: 15, type: "Gbps", price: "xx.xx THB/Month" },

      ],
      selectPackage: null,
      dialogVisible: false,
    };
  },
  props: {
    id: {
      type: String,
      required: true,
    },
  },
  methods:{
    handleCardClick(item){
        this.selectPackage = item;
    },
    confirmPackage(){
        alert(`You have selected ${this.selectPackage.value} ${this.selectPackage.type} Price: ${this.selectPackage.price}.`);
    },
    handleConfirm(){
        this.dialogVisible = false;
        ElNotification({
        title: 'Success',
        message: 'We have received your request. Please wait for approval.',
        type: 'success',
      })
  }
  }
};
</script>

<style scoped>
.card-container {
    gap: 50px;
  display: flex;
  flex-wrap: wrap;

  margin-left: auto;
  margin-right: auto;
  width: 1250px;
}
.select-section {
  margin-top: 10px; /* <--- ลดระยะห่างด้านบนของส่วน Select ที่นี่ (เปลี่ยนเป็นค่าที่ต้องการ) */
}
.select{
    margin-bottom: -10px;
}

.card-current-package{
    background-color: var(--foundation-quinarynormal);
    border-color: var(--foundation-accentnormal);
}
.el-card {
    border-color: var(--foundation-accentnormal);
  width: 250px;
  font-size: 20px;
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
}
.selected-card{
    background-color: var(--foundation-quinarynormal);
    border-color: var(--foundation-accentnormal);
}
h1 {
  margin-left: auto;
  margin-right: auto;
  width: 1250px;
  font-size: 50px;
  font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
}
p {
  margin-left: auto;
  margin-right: auto;
  width: 1250px;
  height: 20px;
  font-size: 20px;
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
}

.confirm-button{
    font-size: 20px;
    width: 80px;
    height: 40px;
    background-color: var(--foundationsecondarynormal);
    color: var(--foundation-septenarylight-hover);
    margin-left: 86%;

}
.confirm-button:hover{
  background-color: var(--foundationprimarynormal);
  color: var(--foundation-septenarylight-hover);
}
</style>
