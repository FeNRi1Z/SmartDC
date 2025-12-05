<template>
  <div class="login">
    <div class="Welcome">
      <div class="text">Welcome</div>
    </div>
    <el-form :label-position="top">
      <h1>Sign In</h1>
      <el-form-item label="Email" label-position="top" class="email-label">
        <el-input
          v-model="email"
          placeholder="test1234@gmail.com"
          type="email"
          class="email-input"
        ></el-input>
      </el-form-item>
      <el-form-item
        label="Password"
        label-position="top"
        class="password-label"
      >
        <el-input
          v-model="password"
          type="password"
          placeholder="Enter your password"
          show-password
          class="password-input"
        ></el-input>
      </el-form-item>
      <el-form-item class="actions">
        <el-checkbox v-model="rememberMe">Remember Me</el-checkbox>
        <el-button type="primary" @click="onSubmit">Login</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script>
import axios from 'axios';
import { useTaskStore } from '../Stores/TaskStore.js';
export default {
  name: "Login",
  data() {
    return {
      email: "",
      password: "",
      rememberMe: false,
    };
  },
  setup(){
    const taskStore = useTaskStore();
    return { taskStore };
  },
  methods: {
    onSubmit() {
      axios.post("http://localhost:5181/Auth/login",
        {
          email: this.email,
          password: this.password
        }
      )
      .then(response => {
        // Handle successful login
        console.log("Login Successful:", response.data);
        const token = response.data.data;
        this.taskStore.setToken(token);
        console.log("Stored Token:", token);
        this.$router.push('/dashboard');
      })
      .catch(error => {
        // Handle login error
        console.error("Login Failed:", error);
      });
    },
  },
};
</script>

<style scoped>
.login {
  display: flex;
  flex-direction: row;
  align-items: center;
  height: 100vh;
}
.Welcome {
  width: 60%;
  height: 100vh;
  /* --- 1. เพิ่ม 3 บรรทัดนี้ --- */
  display: flex;
  justify-content: center; /* จัดกลางแนวนอน */
  align-items: center; /* จัดกลางแนวตั้ง */
  background: linear-gradient(
    180deg,
    rgba(138, 174, 224, 1) 0%,
    rgba(99, 142, 203, 1) 50%,
    rgba(57, 88, 134, 1) 100%
  );
}
.text {
  color: #ffffff;
  font-family: "Inter-Regular", Helvetica;
  font-size: clamp(100px, 110px, 140px);
  font-weight: bold;
  line-height: normal;
  position: static; /* ยกเลิก position: absolute; (สำคัญมาก) */
  margin: 0;
}
.el-form {
  background-color: var(--foundationseptenarynormal);
  top: 0;
  width: 40%;
}
h1 {
  font-size: clamp(76px, 78px, 80px);
  font-family: "Inter", Helvetica;
  font-weight: bold;
  color: var(--foundationprimarydark-hover);
  width: 80%;
  margin-left: auto;
  margin-right: auto;
}
:deep(.el-form-item__label),
:deep(.el-checkbox__label) {
  font-size: 24px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
  width: 80%;
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
}

.el-input {
  margin-left: auto;
  margin-right: auto;
  height: 6vh;
  font-size: clamp(18px, 20px, 22px);
  font-family: "Inter", Helvetica;
  margin-top: 2%;
}

:deep(.el-input__inner::placeholder) {
  color: var(--foundation-primarylight-active);
  opacity: 1;
  font-size: clamp(18px, 20px, 22px);
  font-family: "Inter", Helvetica;
}
.actions {
  width: 100%;
  margin-left: auto;
  margin-right: auto;
  display: flex;
  flex-direction: column;
  align-items: flex-start; /* checkbox ชิดซ้าย */
}
:deep(.el-form-item__content) {
  width: 80%;
  margin-left: auto;
  margin-right: auto;
}
.el-button {
  margin-top: 8%;
  width: 100%;
  height: 70px;
  font-size: 34px;
  font-family: "Inter", Helvetica;
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
  border-radius: 5px;
}
.el-button:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundationseptenarynormal);
}
@media screen and (max-width: 760px) {
  .login {
    flex-direction: column;
  }
  .Welcome {
    width: 100%;
    height: 20vh;
  }
  .text {
    font-size: clamp(50px, 60px, 70px);
  }
  .el-form {
    width: 100%;
  }
  h1{
    font-size: clamp(30px, 32px, 34px);
  }
  :deep(.el-form-item__label),
:deep(.el-checkbox__label) {
  font-size: 18px;
}
:deep(.el-input__inner::placeholder) {
  font-size: clamp(14px, 16px, 18px);
}
.el-button {
  margin-top: 5%;
  height: 60px;
  font-size: 28px;
}
}
</style>
