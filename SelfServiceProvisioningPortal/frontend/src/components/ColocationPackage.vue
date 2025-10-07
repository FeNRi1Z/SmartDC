<template>
    <h1>Colocation Management</h1>
  <p class="current-draw-cap">Current Draw Cap</p>
  <p class="current-package">Current Package</p>
  <div class="card-container">
  <el-card class="card-current-package">
    <p>{{ id }}</p>
    <p>5 KVA</p>
        <p>xx.xx THB/Month</p>
  </el-card>
    </div>
    <div class="card-container">
        <p class="select">Select</p>
        <el-card 
        v-for="(item,index) in currentPackages"
        :key="index"
        class="box-card"
        >
        <p>{{ item.value }} {{ item.type }}</p>
        <p>{{ item.price }}</p>
        </el-card>
    </div>
</template>

<script>
export default {
 name: "ColocationPackage",
 data(){
    return {
        currentPackages:[
            {value: 1,type: 'KVA',price: 'xx.xx THB/Month'},
            {value: 2,type: 'KVA',price: 'xx.xx THB/Month'},
            {value: 3,type: 'KVA',price: 'xx.xx THB/Month'},
        {value: 4,type: 'KVA',price: 'xx.xx THB/Month'},
        {value: 5,type: 'KVA',price: 'xx.xx THB/Month'},
        {value: 6,type: 'KVA',price: 'xx.xx THB/Month'},

    ]
 }
},
props:{
    id:{
        type: String,
        required: true
    }
}
}
</script>

<style scoped>
.card-container{
    display: flex;
    flex-wrap: wrap;
    gap: 50px;
    margin-top: 2%;
    margin-left: auto;
    margin-right: auto;
    width: 900px;
}
.el-card{
    width: 250px;
;
    font-size: 20px;
    font-family: "Inter", Helvetica;
    color: var(--foundationprimarydark-hover);
}
h1{
    margin-left: auto;
    margin-right: auto;
    width: 900px;
    font-size: 50px;
    font-weight: bold;
  color: var(--foundationprimarynormal);
  font-family: "Inter", Helvetica;
}
p{
    margin-left: auto;
    margin-right: auto;
    width: 900px;
    font-size: 20px;
    font-family: "Inter", Helvetica;
    color: var(--foundationprimarydark-hover);
}
.current-draw-cap{
    font-size: 24px;
}

</style>