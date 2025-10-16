<template>
  <div>
    <h1>Self-Service Portal</h1>
    <p>Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod
        tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim
        veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea
        commodo consequat. Duis aute irure dolor in reprehenderit in voluptate
        velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint
        occaecat cupidatat non proident, sunt in culpa qui officia deserunt
        mollit anim id est laborum.</p>
    <div v-if="Isshowmore">
      <p>More Details</p>
      <el-button @click="SeeMore">See Less</el-button>
    </div>
    <el-button v-else @click="SeeMore">See More</el-button>
  </div>
</template>

<script>
export default {
    name: 'Homepage',
    data(){
      return{
        Isshowmore: false
      }
    },
    methods:{
      SeeMore(){
        this.Isshowmore = !this.Isshowmore;
      }
    }
}
</script>

<style scoped>

h1 {
    color: var(--foundationprimarynormal);
    font-size: 80px;
    font-family: "Inter", Helvetica;
    font-weight: bold;
    margin-left: 5%;
}
p{
    font-size: 36px;
    color: var(--foundationprimarydark-hover);
    font-family: "Inter", Helvetica;
    margin-left: 5%;
    width: 1160px;

}
.el-button{
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
  background-color: white;
  font-size: 30px;
  height: 60px;
  width: 180px;
  margin-left: 5%;
}
.el-button:hover{
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
}
</style>