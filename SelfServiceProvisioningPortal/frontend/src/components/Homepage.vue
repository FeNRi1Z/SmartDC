<template>
  <div class="homepage">
    <h1>Self-Service Portal</h1>
    <p>
      Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod
      tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim
      veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea
      commodo consequat. Duis aute irure dolor in reprehenderit in voluptate
      velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat
      cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id
      est laborum.
    </p>
    <div v-if="Isshowmore">
      <p>More Details</p>
      <el-button @click="SeeMore">See Less</el-button>
    </div>
    <el-button v-else @click="SeeMore">See More</el-button>
  </div>
</template>

<script>
export default {
  name: "Homepage",
  data() {
    return {
      Isshowmore: false,
    };
  },
  methods: {
    SeeMore() {
      this.Isshowmore = !this.Isshowmore;
    },
  },
};
</script>

<style scoped>
.homepage {
  height: 100%;
  font-family: "Inter", Helvetica;
}
h1 {
  margin-top: 2%;
  color: var(--foundationprimarynormal);
  font-size: clamp(30px, 32px, 34px);
  font-family: "Inter", Helvetica;
  font-weight: bold;
  width: 80%;
  margin-left: auto;
  margin-right: auto;
}
p {
  font-size: clamp(20px, 24px, 26px);
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
  margin-left: auto;
  margin-right: auto;
  width: 80%;
}
.el-button {
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
  background-color: white;
  font-size: 16px;
  padding: clamp(10px, 1vw + 0.3rem, 16px);
  height: 40px;
  margin-left: 10%;
}
.el-button:hover {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
}
@media screen and (max-width: 480px) {
  h1 {
    font-size: 24px;
  }
  p {
    font-size: 16px;
  }
  .el-button {
    font-size: 14px;
    padding: clamp(8px, 1vw + 0.2rem, 12px);
    height: 35px;
  }
}
</style>
