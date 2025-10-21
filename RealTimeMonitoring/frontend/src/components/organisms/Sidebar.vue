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
        >{{ sidebarHeader.icon }}
      </span>
      <h3 v-if="!isCollapsed">{{ sidebarHeader.label }}</h3>
      <button class="icon-btn" @click="$emit('toggleSidebar')">
        <span
          class="material-symbols-rounded"
          :style="{
            fontVariationSettings:
              '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
            'font-size': '1.5rem',
            color: 'var(--septenary-color)',
          }"
          >{{ isCollapsed ? "left_panel_open" : "left_panel_close" }}
        </span>
      </button>
    </div>

    <ul class="sidebar-menu">
      <slot>
        <SidebarItem
          v-for="(item, index) in menuItems"
          :key="index"
          :label="item.label"
          :icon="item.icon"
          :route="item.route"
          :is-collapsed="isCollapsed"
          :is-active="currentRoute === item.route"
        />
      </slot>
    </ul>
  </aside>
</template>

<script>
import SidebarItem from "../molecules/SidebarItem.vue";

export default {
  name: "Sidebar",
  components: { SidebarItem },
  props: {
    isCollapsed: {
      type: Boolean,
      default: false,
    },
    sidebarHeader: {
      type: Object,
      default: () => ({}),
    },
    menuItems: {
      type: Array,
      default: () => [],
    },
  },
  emits: { toggleSidebar: null },
  data() {
    return {
      currentRoute: this.$route.path,
    };
  },
  watch: {
    $route(to) {
      this.currentRoute = to.path;
    },
  },
  methods: {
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
