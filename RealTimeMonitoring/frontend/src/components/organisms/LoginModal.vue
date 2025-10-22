<template>
  <div class="login-wrapper">
    <!-- Left panel -->
    <section class="login-info">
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
    <section class="login-form">
      <div class="form-wrapper">
        <div class="form-header">
          <h1>Login</h1>
          <p class="subtitle">Enter your account details</p>
        </div>
        <form>
          <BaseInput v-model="email" type="email" placeholder="Email" />
          <BaseInput
            v-model="password"
            type="password"
            placeholder="Password"
          />
          <div class="remember">
            <input id="remember" v-model="isRemember" type="checkbox" />
            <label for="remember">Remember me?</label>
          </div>
          <el-button
            size="large"
            color="var(--primary-color)"
            class="btn-login"
            @click="handleLogin"
            >Login</el-button
          >
        </form>
      </div>
    </section>
  </div>
</template>

<script>
import LogoCircle from '../atoms/LogoCircle.vue';
import BaseInput from '../molecules/BaseInput.vue';

export default {
  name: 'LoginModal',
  components: {
    LogoCircle,
    BaseInput,
  },
  data() {
    return {
      email: '',
      password: '',
      isRemember: false,
    };
  },
  methods: {
    handleLogin() {
      alert(
        `Login with: ${this.email} / ${this.password} and ${this.isRemember ? 'Remember me' : "Don't remember me"}`,
      );
      this.$router.push('/dashboard');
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
.login-info,
.login-form {
  flex: 1;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
}

/* Left panel */
.login-info {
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

.login-info h2 {
  font-size: clamp(1rem, 0.7rem + 0.8vw, 1.6rem);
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
  font-size: clamp(0.6rem, 0.45rem + 0.1vw, 0.8rem);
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
.login-form {
  background: white;
  color: var(--primary-color);
}

.form-wrapper {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  justify-content: center;
  gap: 1.5rem;
  width: 80%;
  max-width: 300px;
}

.form-header h1 {
  font-size: clamp(1.8rem, 1.3rem + 1vw, 2.5rem);
  font-weight: 900;
  color: var(--primary-color);
}

.subtitle {
  font-size: clamp(0.8rem, 0.6rem + 0.3vw, 1rem);
  font-weight: 600;
  color: var(--primary-color);
}

form {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  width: 100%;
}

input[type='email'],
input[type='password'] {
  width: 100%;
  border: none;
  border-bottom: 1px solid #ccc;
  padding: 0.5rem 0;
  font-size: clamp(0.9rem, 0.8rem + 0.2vw, 1rem);
}

input::placeholder {
  color: grey;
  font-size: clamp(0.8rem, 0.7rem + 0.2vw, 0.9rem);
}

input:focus {
  outline: none;
  border-bottom-color: var(--primary-color);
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

.btn-login {
  width: 100%;
  color: var(--septenary-color);
  border-radius: 5px;
  font-size: clamp(0.9rem, 0.8rem + 0.3vw, 1rem);
  font-weight: 600;
  transition: background 0.2s ease-in-out;
}

@media (max-width: 900px) and (min-width: 431px) {
  .login-wrapper {
    width: 90%;
    height: auto;
    min-height: 420px;
  }
}

@media (max-width: 430px) {
  .login-wrapper {
    flex-direction: column;
    width: 100%;
    height: 100vh;
    border-radius: 0;
    box-shadow: none;
  }

  .login-info,
  .login-form {
    width: 100%;
    height: 50%;
    padding: 2rem 1.5rem;
  }

  .login-info {
    gap: 3.5rem;
  }

  .details {
    max-width: 90%;
    gap: 1.5rem;
  }

  .logo-wrapper img {
    width: 65px;
  }

  .form-wrapper {
    width: 100%;
    align-items: center;
    text-align: center;
    position: relative;
    height: 100%;
  }

  .form-header {
    width: 100%;
    text-align: left;
  }

  .form-header h1 {
    font-size: clamp(1.4rem, 1rem + 2vw, 2rem);
  }
}
</style>
