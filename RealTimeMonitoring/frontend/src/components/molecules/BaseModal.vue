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
      <div style="display: flex; justify-content: space-between">
        <h2 class="header-title">{{ title }}</h2>
        <el-popconfirm
          v-if="isDeleteBtn"
          title="Are you sure you want to delete this package?"
          width="350"
          confirm-button-text="Delete"
          cancel-button-text="Cancel"
          @confirm="emitConfirmDelete"
        >
          <template #reference>
            <el-button type="danger" text>
              <span class="material-symbols-rounded">delete</span>
            </el-button>
          </template>
          <template #actions="{ confirm, cancel }">
            <el-button size="small" text @click="cancel">Cancel</el-button>
            <el-button
              size="small"
              color="var(--primary-color)"
              @click="confirm"
            >
              Yes
            </el-button>
          </template>
        </el-popconfirm>
      </div>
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

import { ElDialog, ElPopconfirm, ElButton } from 'element-plus';

export default {
  name: 'BaseModal',
  components: {
    ElDialog,
    ElPopconfirm,
    ElButton,
  },
  props: {
    visible: Boolean,
    title: { type: String, default: 'No Title' },
    width: { type: String, default: '600' },
    isCenter: Boolean,
    closeOnClickModal: Boolean,
    closeOnPressESC: Boolean,
    isDeleteBtn: { type: Boolean, default: false },
  },
  emits: ['update:visible', 'confirm', 'cancel', 'confirm-delete'],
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
    emitConfirmDelete() {
      this.$emit('confirm-delete');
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
