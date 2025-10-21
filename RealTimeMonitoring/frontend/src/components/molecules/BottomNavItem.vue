<template>
  <div class="bottom-nav-item" :class="{ active: isActive }" @click="goTo">
    <span
      v-if="label"
      class="material-symbols-rounded nav-icon"
      :style="{
        fontVariationSettings:
          '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
        'font-size': '1rem',
      }"
    >
      {{ icon }}
    </span>
    <span>{{ label }}</span>
  </div>
</template>

<script>
export default {
  name: "BottomNavItem",
  props: {
    label: {
      type: String,
      required: true,
    },
    icon: {
      type: String,
      default: null,
    },
    route: {
      type: String,
      default: null,
    },
    isActive: Boolean,
  },
  methods: {
    goTo() {
      if (this.route) this.$router.push(this.route);
    },
  },
};
</script>

<style scoped>
.bottom-nav-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  flex: 1 1 0;
  min-width: calc(100% / 4);
  height: 100%;
  text-align: center;
  padding: 0.5rem;
  font-size: 0.8rem;
  color: var(--septenary-color);
  transition: all 0.25s ease;
  white-space: nowrap;
}

:deep(.bottom-nav-scroll:has(.bottom-nav-item:nth-child(5))) .bottom-nav-item {
  flex: 0 0 auto;
  width: auto;
  min-width: 70px;
}

.bottom-nav-item.active {
  background-color: var(--senary-color);
  color: black;
  font-weight: 400;
}

.bottom-nav-item .nav-icon {
  display: block;
  font-size: 1.2rem;
  margin-bottom: 0.1rem;
}
</style>
