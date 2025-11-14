<template>
  <aside :class="['sidebar', { collapsed: isCollapsed }]">
    <div class="sidebar-header" :class="{ collapsed: isCollapsed }">
      <span
        v-if="!isCollapsed"
        class="material-symbols-rounded"
        :style="{
          fontVariationSettings:
            '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
          'font-size': '2rem',
          color: 'var(--septenary-color)',
        }"
        >{{ currentSidebarHeader.icon }}
      </span>
      <h3 v-if="!isCollapsed">{{ currentSidebarHeader.label }}</h3>
      <button class="icon-btn" @click="toggleSidebar">
        <span
          class="material-symbols-rounded"
          :style="{
            fontVariationSettings:
              '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
            'font-size': '1.5rem',
            color: 'var(--septenary-color)',
          }"
          >{{ isCollapsed ? 'left_panel_open' : 'left_panel_close' }}
        </span>
      </button>
    </div>

    <ul class="sidebar-menu">
      <slot>
        <SidebarItem
          v-for="(item, index) in currentSidebarMenus"
          :key="index"
          :label="item.label"
          :icon="item.icon"
          :route="item.route"
          :is-active="isRouteActive(item.route)"
        />
      </slot>
    </ul>
  </aside>
</template>

<script>
import SidebarItem from '../molecules/SidebarItem.vue';
import { useUiStore } from '../../store/ui';
import { mapState } from 'pinia';
import { mapActions } from 'pinia';

export default {
  name: 'Sidebar',
  components: { SidebarItem },
  data() {
    return {
      currentRoute: this.$route.path,
    };
  },
  computed: {
    ...mapState(useUiStore, ['isCollapsed']),
    currentSidebarHeader() {
      const uiStore = useUiStore();
      return uiStore.currentSidebarHeader(this.$route.path);
    },
    currentSidebarMenus() {
      const uiStore = useUiStore();
      return uiStore.currentSidebarMenus(this.$route.path);
    },
  },
  watch: {
    $route(to) {
      this.currentRoute = to.path;
    },
  },
  methods: {
    ...mapActions(useUiStore, ['toggleSidebar']),
    isRouteActive(route) {
      return this.$route.path.startsWith(route);
    },
    goTo(route) {
      this.$router.push(route);
    },
  },
};
</script>

<style scoped>
.sidebar {
  width: clamp(200px, 20%, 250px);
  background-color: var(--senary-color);
  transition: all 0.25s ease;
  display: flex;
  flex-direction: column;
  overflow-y: auto;
  gap: 0.5rem;
}

.sidebar.collapsed {
  width: 65px;
}

.sidebar-header {
  background-color: var(--primary-color);
  color: var(--septenary-color);
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.8rem;
  font-weight: 700;
  height: 65px;
}

.sidebar-header.collapsed {
  justify-content: center;
}

.icon-btn {
  background: none;
  border: none;
  cursor: pointer;
}

.sidebar-menu {
  list-style: none;
  padding: 0;
  display: flex;
  justify-content: center;
  align-items: center;
  flex-direction: column;
  gap: 0.3rem;
}
</style>
