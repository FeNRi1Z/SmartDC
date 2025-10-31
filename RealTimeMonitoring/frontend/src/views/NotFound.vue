<template>
  <div class="not-found-container">
    <h1>404 - Page Not Found</h1>
    <p>Sorry, the page you are looking for does not exist.</p>
    <router-link to="/">Go to Homepage</router-link>
  </div>
</template>

<script>
export default {
  name: 'NotFound',
};
</script>

<style scoped>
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
