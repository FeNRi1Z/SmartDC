<template>
  <div class="page-setup">
    <LoginModal />
  </div>
</template>

<script>
import LoginModal from "../components/organisms/LoginModal.vue";

export default {
  name: "LoginPage",
  components: {
    LoginModal,
  },
};
</script>

<style scoped>
.page-setup {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  font-family: var(--font-base);
}
</style>
