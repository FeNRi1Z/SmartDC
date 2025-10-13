<template>
    <div>
  <h1>Colocation Management</h1>
  <p class="current-draw-cap">Current Draw Cap</p>
  <p class="current-package">Current Package</p>
  <div class="card-container">
    <el-card class="card-current-package">

      <p>15 KVA</p>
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
  name: "ColocationPackage",
  data() {
    return {
      currentPackages: [
        { value: 1, type: "KVA", price: "xx.xx THB/Month" },
        { value: 2, type: "KVA", price: "xx.xx THB/Month" },
        { value: 3, type: "KVA", price: "xx.xx THB/Month" },
        { value: 4, type: "KVA", price: "xx.xx THB/Month" },
        { value: 5, type: "KVA", price: "xx.xx THB/Month" },
        { value: 6, type: "KVA", price: "xx.xx THB/Month" },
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
    handleConfirm(){
        this.dialogVisible = false;
        ElNotification({
        title: 'Success',
        message: 'We have received your request. Please wait for approval.',
        type: 'success',
      })
  }
}
}
</script>

<style scoped>
.card-container {
    gap: 50px;
  display: flex;
  flex-wrap: wrap;

  margin-left: auto;
  margin-right: auto;
  width: 900px;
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
  width: 900px;
  font-size: 50px;
  font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
}
p {
  margin-left: auto;
  margin-right: auto;
  width: 900px;
  height: 20px;
  font-size: 20px;
  font-family: "Inter", Helvetica;
  color: var(--foundationprimarydark-hover);
}
.current-draw-cap {
  font-size: 24px;
}
.confirm-button{
    font-size: 20px;
    width: 12%;
    height: 40px;
    background-color: var(--foundationsecondarynormal);
    color: var(--foundation-septenarylight-hover);
    margin-left: 82%;

}
.confirm-button:hover{
  background-color: var(--foundationprimarynormal);
  color: var(--foundation-septenarylight-hover);
}
@media screen and (max-width: 760px){
  h1{
    font-size: 30px;
    width: 90%
  }
  .current-draw-cap {
  font-size: 20px;
  }
  .current-draw-cap, .current-package{
    width: 90%;
    font-size: 16px;
  }
  .select{
    width: 100%;
  }
  .el-card{
    width: clamp(25%,0.26vw, 27%);

  }
  p{
    font-size: clamp(0.8rem, 1vw, 1.2rem);
    width: 100%;
  }
  .card-container{
    width: 90%;
  }
  .confirm-button{
    font-size: 16px;
  }
}
</style>
