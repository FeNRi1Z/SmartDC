<template>
  <ElWatermark :content="['SmartDC']">
    <div class="main-wrapper">
      <div class="not-found-container">
        <h1>404 - Page Not Found</h1>
        <p>Sorry, the page you are looking for does not exist.</p>
        <router-link to="/">Go to Homepage</router-link>
      </div>
    </div>
  </ElWatermark>
</template>

<script>
import { ElWatermark } from 'element-plus';

export default {
  name: 'NotFound',
  components: {
    ElWatermark,
  },
};
</script>

<style scoped>
.main-wrapper {
  height: 100vh;
  display: flex;
  justify-content: center;
  align-items: center;
}

.not-found-container {
  text-align: center;
  padding: 50px;
}
h1 {
  color: var(--primary-color);
}
p {
  margin-bottom: 20px;
}
</style>
