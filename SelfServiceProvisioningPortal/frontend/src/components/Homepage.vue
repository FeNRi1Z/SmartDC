<template>
  <div class="homepage">
    <div class="header">
      <h1>Manage Your Rack Services, Instantly.</h1>
    </div>
    <div class="subheader">
      <p>
        Adjust your bandwidth and power caps 24/7. No waiting, no calls needed.
      </p>
    </div>
    <div class="action-button">
      <el-button @click="next">Manage your package</el-button>
    </div>
    <div class="feature-header">
      <h4>Features</h4>
    </div>
    <div class="feature-container">
      <el-card @click="$router.push('/Dashboard')">
        <h3>Dashboard</h3>
        <p>View a summary of all your services at a glance.</p>
      </el-card>
      <el-card @click="$router.push('/Management/Bandwidth')">
        <h3>Package Management</h3>
        <p>Manage your two package types: bandwidth and current draw cap.</p>
      </el-card>
      <el-card @click="$router.push('/Events')">
        <h3>Events</h3>
        <p>Track all changes and status updates related to your packages.</p>
      </el-card>
      <el-card @click="$router.push('/UserInformation')">
        <h3>User Settings</h3>
        <p>Update your profile information and manage notification preferences.</p>
      </el-card>
    </div>
  </div>
</template>

<script>
export default {
  name: "Homepage",
  data() {
    return {};
  },
  methods: {
    next() {
      this.$router.push("/Management/Bandwidth");
    },
  },
};
</script>

<style scoped>
.homepage {
  height: 100%;
  font-family: "Inter", Helvetica;
}
.header,
.subheader,
.action-button,.feature-header {
  width: 80%;
  margin-left: auto;
  margin-right: auto;
}
.action-button{
  display: flex;
  justify-content: center;
}
h4{
  font-size: 24px;
  color: var(--foundationprimarynormal);
  font-weight: bold;
}
h1 {
  margin-top: 5%;
  color: var(--foundationprimarynormal);
  font-size: clamp(52px, 60px, 64px);
  font-family: "Inter", Helvetica;
  font-weight: bold;
  width: 80%;
  margin-left: auto;
  margin-right: auto;
  text-align: center;
}
p {
  font-size: clamp(20px, 24px, 26px);
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
  margin-left: auto;
  margin-right: auto;
  width: 80%;
  text-align: center;
}
.el-button {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
  font-size: 24px;
  padding: clamp(10px, 1vw + 0.3rem, 16px);
  height: 50px;
  border-radius: 5px;
}
.el-button:hover {
  color: var(--foundationsecondarynormal);
  border-color: var(--foundationsecondarynormal);
  background-color: white;
}
.feature-container{
  display: flex;
  flex-wrap: wrap;
  width: 80%;
  gap: 10px;
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
}
.el-card{
  width: 23%;
  justify-content: center;
  display: flex;
  border-radius: 10px;
}
.el-card h3{
  text-align: center;
  color: var(--foundationprimarynormal);
  font-size: clamp(20px, 22px, 24px);
}
.el-card p{
  text-align: center;
  color: var(--foundationprimarydark-hover);
  font-size: clamp(16px, 18px, 20px);
}
@media screen and (max-width: 480px) {
  h1 {
    font-size: 36px;
  }
  h4{
    font-size: 20px;
  }
  p {
    font-size: 16px;
  }
  .el-button {
    font-size: 14px;
    padding: clamp(8px, 1vw + 0.2rem, 12px);
    height: 35px;
  }
  .el-card{
  width: 100%;
  height: 100px;
  --el-card-padding: 0px;
}
.el-card h3{
  font-size: clamp(16px, 18px, 20px);
}
.el-card p{
  text-align: center;
  color: var(--foundationprimarydark-hover);
  font-size: clamp(12px, 14px, 16px);
}
}
</style>
