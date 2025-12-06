<template>
  <div class="main-layout">
    <Navbar />

    <div class="body-layout">
      <Sidebar v-if="!isMobile" />

      <main class="main-content" :class="{ expanded: isCollapsed || isMobile }">
        <div class="breadcrumb-wrapper">
          <el-breadcrumb separator=">">
            <el-breadcrumb-item
              v-for="(item, index) in breadcrumbItems"
              :key="index"
              v-bind="index < breadcrumbItems.length - 1 ? { to: item.to } : {}"
              :class="{ active: index === breadcrumbItems.length - 1 }"
            >
              {{ item.label }}
            </el-breadcrumb-item>
          </el-breadcrumb>
        </div>
        <router-view />
      </main>
    </div>

    <BottomNav v-if="isMobile" />
  </div>
</template>

<script>
import Navbar from '../components/organisms/Navbar.vue';
import Sidebar from '../components/organisms/Sidebar.vue';
import BottomNav from '../components/organisms/BottomNav.vue';
import { ElBreadcrumb, ElBreadcrumbItem } from 'element-plus';

import { useUiStore } from '../store/ui';
import { useReportStore } from '../store/report';
import { mapState, mapActions } from 'pinia';

export default {
  name: 'MainLayout',
  components: {
    Navbar,
    Sidebar,
    BottomNav,
    ElBreadcrumb,
    ElBreadcrumbItem,
  },
  data() {
    return {
      currentRoute: this.$route.name,
    };
  },
  computed: {
    ...mapState(useUiStore, ['isCollapsed', 'isMobile']),
    ...mapState(useReportStore, ['template']),
    breadcrumbItems() {
      const parts = this.$route.path.split('/').filter(Boolean);
      const breadcrumbs = [];
      let path = '';

      for (let i = 0; i < parts.length; i++) {
        path += '/' + parts[i];

        let label = parts[i].replace(/-/g, ' ');
        label = label.charAt(0).toUpperCase() + label.slice(1);

        // --- 1) พิเศษสำหรับหน้า report ---
        // /report/<id>
        if (parts[0] === 'report' && i === 1 && this.template) {
          label = this.template.report_name;
        }

        // --- 2) กรณีพิเศษของ monitor (กฎเดิม) ---
        if (parts[i - 1] === 'monitor') {
          break;
        }

        breadcrumbs.push({
          label,
          to: i < parts.length - 1 ? path : null,
        });
      }

      return breadcrumbs;
    },
  },
  watch: {
    $route(to) {
      this.currentRoute = to.path;
    },
  },
  mounted() {
    this.handleResize();
    window.addEventListener('resize', this.handleResize);
  },
  beforeUnmount() {
    window.removeEventListener('resize', this.handleResize);
  },
  methods: {
    ...mapActions(useUiStore, ['toggleSidebar', 'handleResize']),
  },
};
</script>

<style scoped>
.main-layout {
  display: flex;
  flex-direction: column;
  height: 100vh;
  background-color: var(--septenary-color);
}

.body-layout {
  flex: 1;
  display: flex;
  overflow: hidden;
}

.main-content {
  display: flex;
  flex-direction: column;
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  transition: all 0.3s ease;
  padding: 1rem;
  scroll-behavior: smooth;
}

.main-content.expanded {
  margin-left: 0;
}

.breadcrumb-wrapper {
  display: flex;
  align-items: center;
  padding: 0.5rem;
}

.el-breadcrumb {
  font-size: 0.85rem;
}

.breadcrumb-wrapper :deep(.el-breadcrumb__inner:hover) {
  color: var(--primary-color);
  cursor: pointer;
}

.breadcrumb-wrapper :deep(.el-breadcrumb__item.active .el-breadcrumb__inner) {
  color: var(--primary-color);
  font-weight: 600;
  cursor: default;
  pointer-events: none; /* ✅ ปิดการคลิก */
}

.breadcrumb-wrapper
  :deep(.el-breadcrumb__item:not(.active) .el-breadcrumb__inner:hover) {
  color: var(--primary-color);
  text-decoration: underline;
}

.bottom-nav::-webkit-scrollbar {
  display: none;
}

@media (max-width: 430px) {
  .body-layout {
    flex-direction: column;
  }
}
</style>
