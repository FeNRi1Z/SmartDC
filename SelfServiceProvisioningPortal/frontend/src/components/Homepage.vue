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
    font-size: clamp(50px, 5vw + 0.5rem, 80px);
    font-family: "Inter", Helvetica;
    font-weight: bold;
    width: 80%;
    margin-left: auto;
    margin-right: auto;
}
p{
    font-size: clamp(30px, 3.5vw + 0.5rem, 36px);
    color: var(--foundationprimarydark-hover);
    font-family: "Inter", Helvetica;
    margin-left: auto;
    margin-right: auto;
    width: 80%;

}
.el-button{
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
  background-color: white;
  font-size: clamp(18px, 1.5vw + 0.5rem, 30px);
  padding: clamp(10px, 1vw + 0.5rem, 20px);
  height: 60px;
  margin-left: 10%;
}
.el-button:hover{
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
}
</style>