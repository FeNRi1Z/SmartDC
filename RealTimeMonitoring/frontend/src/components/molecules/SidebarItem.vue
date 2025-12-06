<template>
  <li
    class="menu-item"
    :class="{ active: isActive, collapsed: isCollapsed }"
    @click="goTo"
  >
    <span
      v-if="icon"
      class="material-symbols-rounded"
      :style="{
        fontVariationSettings:
          '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
        'font-size': '1.5rem',
        color: 'black',
      }"
    >
      {{ icon }}
    </span>
    <span v-if="!isCollapsed" class="sidebar-item-label">{{ label }}</span>
  </li>
</template>

<script>
import { useUiStore } from '../../store/ui';
import { mapState } from 'pinia';

export default {
  name: 'SidebarItem',
  props: {
    label: { type: String, default: null },
    icon: { type: String, default: null },
    route: { type: String, default: null },
    isActive: Boolean,
  },
  computed: {
    ...mapState(useUiStore, ['isCollapsed']),
  },
  methods: {
    goTo() {
      if (this.route) this.$router.push(this.route);
      console.log('isActive: ', this.isActive);
    },
  },
};
</script>

<style scoped>
.menu-item {
  display: flex;
  align-items: center;
  gap: 0.8rem;
  padding: 0.4rem 1rem;
  cursor: pointer;
  transition: all 0.25s ease;
  max-width: 236px;
  height: 40px;
  width: 95%;
  border-radius: 5px;
  font-weight: 400;
}

.menu-item:hover {
  background-color: var(--quinary-color);
}

.menu-item.active {
  background-color: var(--septenary-color);
  border: 1px solid var(--quinary-color);
}

.menu-item.collapsed {
  justify-content: center;
}

.menu-item,
.menu-item * {
  transition:
    color 0.2s ease,
    background-color 0.2s ease,
    border-color 0.2s ease;
}

.sidebar-item-label {
  font-size: clamp(0.85rem, 1.5vw, 1rem);
}
</style>
