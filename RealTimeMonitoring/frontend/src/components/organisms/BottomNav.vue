<template>
  <nav class="bottom-nav">
    <div class="bottom-nav-scroll">
      <BottomNavItem
        v-for="(item, index) in currentSidebarMenus"
        :key="index"
        :label="item.label"
        :icon="item.icon"
        :route="item.route"
        :is-active="isRouteActive(item.route)"
      />
    </div>
  </nav>
</template>

<script>
import BottomNavItem from '../molecules/BottomNavItem.vue';
import { useUiStore } from '../../store/ui';
import { mapState } from 'pinia';

export default {
  name: 'BottomNav',
  components: {
    BottomNavItem,
  },
  computed: {
    ...mapState(useUiStore, ['currentSidebarMenus']),
    currentSidebarMenus() {
      const uiStore = useUiStore();
      return uiStore.currentSidebarMenus(this.$route.path);
    },
  },
  methods: {
    isRouteActive(route) {
      return this.$route.path.startsWith(route);
    },
  },
};
</script>

<style scoped>
.bottom-nav {
  background-color: var(--primary-color);
  color: var(--septenary-color);
  height: fit-content;
  overflow-x: auto;
  scrollbar-width: none;
  -ms-overflow-style: none;
}

.bottom-nav-scroll {
  display: flex;
  flex-wrap: nowrap;
  width: 100%;
  overflow-x: auto;
  scroll-behavior: smooth;
  -webkit-overflow-scrolling: touch;
}
</style>
