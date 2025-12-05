<template>
  <el-dialog
    :model-value="visible"
    :title="title"
    :width="computedWidth"
    :top="'10vh'"
    :align-center="isCenter"
    :close-on-click-modal="closeOnClickModal"
    :close-on-press-escape="closeOnPressESC"
    :show-close="false"
    :class="['base-modal', { 'base-modal--mobile': isMobile }]"
    @close="emitCancel"
  >
    <template #header>
      <h2 class="header-title">{{ title }}</h2>
    </template>

    <div class="modal-body">
      <slot />
    </div>

    <!-- Footer -->
    <template #footer>
      <slot name="footer" :confirm="emitConfirm" :cancel="emitCancel" />
    </template>
  </el-dialog>
</template>

<script>
import { mapActions } from 'pinia';
import { useUiStore } from '../../store/ui';
import { mapState } from 'pinia';

import { ElDialog } from 'element-plus';

export default {
  name: 'BaseModal',
  components: {
    ElDialog,
  },
  props: {
    visible: Boolean,
    title: { type: String, default: 'No Title' },
    width: { type: String, default: '600' },
    isCenter: Boolean,
    closeOnClickModal: Boolean,
    closeOnPressESC: Boolean,
  },
  emits: ['update:visible', 'confirm', 'cancel'],
  data() {
    return {};
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    computedWidth() {
      return this.isMobile ? '92vw' : this.width;
    },
  },
  mounted() {
    window.addEventListener('resize', this.handleResize);
  },
  beforeUnmount() {
    window.removeEventListener('resize', this.handleResize);
  },
  methods: {
    ...mapActions(useUiStore, ['handleResize']),
    emitConfirm() {
      this.$emit('confirm');
    },
    emitCancel() {
      this.$emit('update:visible', false);
      this.$emit('cancel');
    },
  },
};
</script>

<style scoped>
.modal-body {
  padding: 0;
}

.header-title {
  color: var(--primary-color);
  padding: 0;
}
</style>
