<template>
  <div class="login-wrapper">
    <!-- Left panel -->
    <section class="left-section">
      <h2>Welcome to</h2>
      <div class="details">
        <div class="logo-wrapper">
          <LogoCircle />
          <h3>SmartDC<br /><span>Real-time Monitoring</span></h3>
        </div>
        <p>
          The Real-time Monitoring System is designed to continuously track and
          analyze data center conditions in real time. By collecting sensor data
          such as temperature, humidity, power and cctv. The system ensures
          efficient monitoring and early anomaly detection.
        </p>
      </div>
    </section>
    <!-- Right panel -->
    <section class="right-section">
      <div class="form-wrapper">
        <div class="form-header">
          <h1>Login</h1>
          <p>Enter your account details</p>
        </div>
        <form @submit.prevent="validateAndLogin">
          <el-form
            ref="loginFormRef"
            :model="loginForm"
            :rules="validationRules"
            label-position="top"
          >
            <el-form-item label="Email" prop="email">
              <el-input
                v-model="loginForm.email"
                type="email"
                placeholder="Enter your email address"
                clearable
                @input="$refs.loginFormRef.clearValidate('email')"
              />
            </el-form-item>

            <el-form-item label="Password" prop="password">
              <el-input
                v-model="loginForm.password"
                type="password"
                placeholder="Enter your password"
                show-password
                @input="$refs.loginFormRef.clearValidate('password')"
              />
            </el-form-item>

            <div class="remember">
              <input id="remember" v-model="isRemember" type="checkbox" />
              <label for="remember">Remember me?</label>
            </div>
          </el-form>
          <el-button
            size="large"
            color="var(--primary-color)"
            class="btn-login"
            @click="validateAndLogin"
          >
            Login
          </el-button>
        </form>
      </div>
    </section>
  </div>
</template>

<script>
import { useAuthStore } from '../../store/auth';

import LogoCircle from '../atoms/LogoCircle.vue';
import { mapWritableState } from 'pinia';

export default {
  name: 'LoginModal',
  components: {
    LogoCircle,
  },
  data() {
    return {
      loginForm: {
        email: '',
        password: '',
      },
      validationRules: {
        email: [
          {
            required: true,
            message: 'Please enter your email',
          },
          {
            type: 'email',
            message: 'Please enter a valid email address',
          },
        ],
        password: [
          {
            required: true,
            message: 'Please enter your password',
          },
        ],
      },
    };
  },
  computed: {
    ...mapWritableState(useAuthStore, ['loading', 'isRemember', 'error']),
  },
  methods: {
    async validateAndLogin() {
      this.$refs.loginFormRef.validate(async (valid) => {
        if (!valid) return;

        const auth = useAuthStore();
        const success = await auth.login(
          this.loginForm.email,
          this.loginForm.password,
        );

        if (success) {
          alert('Login successfully');
          this.$router.push('/dashboard');
        } else {
          alert(auth.error || 'Login failed');
        }
      });
    },
  },
};
</script>

<style>
/* Login container */
.login-wrapper {
  display: flex;
  flex-direction: row;
  width: 900px;
  height: 500px;
  background: white;
  border-radius: 5px;
  overflow: hidden;
  box-shadow: 0 4px 20px rgba(4, 4, 50, 0.25);
  transition: all 0.3s ease;
}

/* Both panels shared structure */
.left-section,
.right-section {
  flex: 1;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
}

/* Left panel */
.left-section {
  background: linear-gradient(
    0deg,
    var(--primary-color),
    var(--secondary-color),
    var(--accent-color)
  );
  color: #fff;
  text-align: center;
  gap: 3.5em;
}

.left-section h2 {
  font-size: 1.6rem;
  font-weight: 600;
}

.details {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: clamp(1.5rem, 1rem + 1vw, 3rem);
  max-width: 85%;
}

.details p {
  max-width: 312px;
  font-size: clamp(0.7rem, 0.45rem + 0.1vw, 1rem);
  line-height: 1.4;
}

.logo-wrapper {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.5rem;
}

.logo-wrapper h3 {
  font-size: clamp(0.9rem, 0.7rem + 0.3vw, 1.1rem);
  font-weight: 600;
}

/* Right panel */
.right-section {
  background: white;
  color: var(--primary-color);
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
}

.form-wrapper {
  display: flex;
  flex-direction: column;
  align-items: stretch;
  justify-content: center;
  gap: 1.5rem;
  width: 80%;
  max-width: 300px;
}

.form-header {
  width: 100%;
  text-align: left;
}

.form-header h1 {
  font-size: clamp(1.8rem, 1.3rem + 1vw, 2.5rem);
  font-weight: 900;
  color: var(--primary-color);
}

.form-header p {
  font-size: clamp(0.8rem, 0.6rem + 0.3vw, 1rem);
  font-weight: 600;
  color: var(--primary-color);
}

.remember {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.remember input[type='checkbox'] {
  accent-color: var(--primary-color);
  cursor: pointer;
}

.remember label {
  font-size: clamp(0.8rem, 0.7rem + 0.2vw, 0.9rem);
  color: grey;
  cursor: pointer;
}

@media (max-width: 900px) and (min-width: 501px) {
  .login-wrapper {
    width: 90%;
    height: auto;
    min-height: 420px;
  }
}

@media (max-width: 500px) {
  .login-wrapper {
    flex-direction: column;
    width: 100%;
    height: 100vh;
    border-radius: 0;
    box-shadow: none;
  }

  .left-section,
  .right-section {
    width: 100%;
    height: 50%;
    padding: 2rem 1.5rem;
  }

  .left-section {
    gap: 3.5rem;
  }

  .details {
    max-width: 90%;
    gap: 1.5rem;
  }

  .el-form {
    width: 100%;
    gap: 1rem;
  }

  .el-form-item__label {
    font-size: 0.8rem;
  }

  .el-input__inner {
    font-size: 0.9rem;
  }
}

/* ===== 修正 Element Plus Layout Conflicts ===== */

/* ให้ Element Plus form ใช้ flex เหมือนเดิม */
.el-form {
  display: flex !important;
  flex-direction: column !important;
  justify-content: center !important;
  gap: 1.5rem;
  width: 100% !important;
}

/* ลบ margin-bottom ของ el-form-item เพื่อไม่ให้ซ้อนกับ gap */
.el-form-item {
  margin-bottom: 0 !important;
}

/* จัด label ของ el-form-item ให้เหมือน placeholder เดิม */
.el-form-item__label {
  font-size: clamp(0.8rem, 0.7rem + 0.2vw, 0.9rem);
  font-weight: 600;
  color: var(--primary-color);
  margin-bottom: 0.25rem;
}

/* ปรับ el-input ให้อารมณ์เหมือน input เดิม */
.el-input__wrapper {
  border: none;
  border-bottom: 1px solid #ccc;
  border-radius: 0 !important;
  box-shadow: none !important;
  padding: 0 !important;
  height: auto !important;
  transition: border-color 0.2s ease !important;
}

.el-input__inner {
  padding: 0.5rem 0;
  font-size: clamp(0.9rem, 0.8rem + 0.2vw, 1rem);
}

/* เวลา focus */
.el-input__wrapper.is-focus {
  border-bottom-color: var(--primary-color) !important;
}

/* ปรับ label กับ error message ให้ระยะไม่ห่างเกิน */
.el-form-item__error {
  font-size: 0.75rem;
  color: var(--danger-color);
  margin-top: 0.25rem;
}

/* ปุ่ม Login ของ Element Plus */
.btn-login {
  width: 100% !important;
  margin: 1rem auto 0 auto !important;
  text-align: center;
  justify-content: center !important;
  color: var(--septenary-color) !important;
  border-radius: 5px !important;
  font-family: var(--font-base);
  font-size: clamp(0.9rem, 0.8rem + 0.3vw, 1rem) !important;
  font-weight: 800 !important;
}
</style>
