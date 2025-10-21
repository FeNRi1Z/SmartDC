<template>
  <div class="logo">
    <img src="../../assets/images/logo/SmartDC_logo.png" alt="SmartDC" />
    <span>SmartDC</span>
  </div>
</template>

<script>
export default {
  name: "NavbarLogo",
};
</script>

<style scoped>
.logo {
  display: flex;
  align-items: center;
  gap: 1px;
  background-color: var(--septenary-color);
  border-radius: 5px;
  padding: clamp(2px, 1vw, 5px);
  transition: all 0.2s ease;
}

.logo img {
  width: clamp(35px, 4vw, 45px);
  height: clamp(35px, 4vw, 45px);
  object-fit: contain;
}

.logo span {
  font-size: clamp(0.9rem, 1.5vw, 1.1rem);
  font-weight: 800;
  color: var(--primary-color);
  white-space: nowrap;
}
</style>
