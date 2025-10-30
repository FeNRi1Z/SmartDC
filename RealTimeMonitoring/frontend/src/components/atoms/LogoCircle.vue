<template>
  <div class="image-bg">
    <img src="../../assets/images/logo/SmartDC_logo.png" alt="SmartDC logo" />
  </div>
</template>

<script>
export default {
  name: 'LogoCircle',
};
</script>

<style>
img {
  width: 80%;
  height: auto;
}

.image-bg {
  width: clamp(90px, 8vw, 100px);
  aspect-ratio: 1 / 1;
  background: white;
  border-radius: 50%;
  display: flex;
  justify-content: center;
  align-items: center;
}
</style>
