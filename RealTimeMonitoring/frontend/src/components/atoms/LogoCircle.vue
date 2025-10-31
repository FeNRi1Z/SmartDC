<template>
  <div class="image-bg">
    <img
      src="../../assets/images/logo/SmartDC_logo_bg.png"
      alt="SmartDC logo"
    />
  </div>
</template>

<script>
export default {
  name: 'LogoCircle',
};
</script>

<style scoped>
img {
  width: 100%;
  height: auto;
}

.image-bg {
  width: clamp(95px, 8vw, 100px);
  aspect-ratio: 1 / 1;
  display: flex;
  justify-content: center;
  align-items: center;
}
</style>
