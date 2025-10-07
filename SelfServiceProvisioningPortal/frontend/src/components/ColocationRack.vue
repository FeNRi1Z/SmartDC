<template>
  <h1>Colocation Management</h1>
  <p>Select rack and click next to edit your package</p>
  <el-table :data="tableRack" border style="width: 950px" :cellStyle="cellStyle" 
  :header-cell-style="{
    backgroundColor: 'var(--foundationprimarynormal)',
    color: 'var(--foundationseptenarynormal)',
    fontWeight: 'bold',
    textAlign: 'left',
    fontSize: '24px',
    height: '80px'
  }"
  :row-style="{ height: '60px' }"
  highlight-current-row
  @current-change="handleCurrentChange"
    :row-class-name="tableRowClassName"
  >
    <el-table-column prop="rack" label="Rack" width="440" />
    <el-table-column prop="location" label="Location" width="340" />
    <el-table-column prop="current" label="Current" />
  </el-table>
  <el-button class="next-page" type="primary" @click="goToNextPage">Next</el-button>
</template>

<script>
export default {
 name: 'ColocationRack',
 data(){
    return{
        currentRow: null,
        tableRack:[
            {
                rack: "A01",
                location: "Room XX",
                current: "xx.xx KVA"
            },
             {
                rack: "B12",
                location: "Room XX",
                current: "xx.xx KVA"
            },
             {
                rack: "C43",
                location: "Room XX",
                current: "xx.xx KVA"
            },
             {
                rack: "D27",
                location: "Room XX",
                current: "xx.xx KVA"
            },
             {
                rack: "D28",
                location: "Room XX",
                current: "xx.xx KVA"
            }
        ]
    }
 },
 methods:{
    handleCurrentChange(val) {
      this.currentRow = val;
    },
    tableRowClassName({ row }) {
      return row === this.currentRow ? "custom-current-row" : "";
    },
    goToNextPage(){
        this.$router.push({
    name: 'ColocationPackage',       // ใช้ชื่อ route
    params: { id: this.currentRow.rack } // ต้องตรงกับ :id ใน path
  })
    }
 }
}
</script>

<style scoped>
.el-table {
  margin-top: 2%;
  margin-left: auto;
  margin-right: auto;
  font-size: 20px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}
h1{
  width: 950px;
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  color: var(--foundationprimarynormal);
  font-size: 70px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
p{
    width: 950px;
  margin-left: auto;
  margin-right: auto;
    color: var(--foundationprimarydark-hover);
  font-size: 20px;
  font-family: "Inter", Helvetica;

}
.next-page{
    font-size: 24px;
    width: 80px;
    height: 40px;
    background-color: var(--foundationsecondarynormal);
    color: var(--foundationseptenarynormal);
    margin-left: 73%;
    margin-top: 5%;
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;
  color: white; /* สีตัวหนังสือ */
}
</style>