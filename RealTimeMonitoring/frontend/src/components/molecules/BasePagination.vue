<template>
  <div class="pagination-wrapper">
    <el-pagination
      v-model:current-page="localPage"
      :page-size="pageSize"
      :layout="layout"
      :total="total"
      background
      @current-change="onPageChange"
    />
  </div>
</template>

<script>
import { ElPagination } from 'element-plus';

export default {
  name: 'BasePagination',
  components: { ElPagination },
  props: {
    total: {
      type: Number,
      required: true,
    },
    modelValue: {
      type: Number,
      default: 1,
    },
    pageSize: {
      type: Number,
      default: 15,
    },
    layout: {
      type: String,
      default: 'prev, pager, next',
    },
  },
  emits: ['update:modelValue', 'change'],
  data() {
    return {
      localPage: this.modelValue,
    };
  },
  watch: {
    modelValue(val) {
      this.localPage = val;
    },
  },
  methods: {
    onPageChange(newPage) {
      this.$emit('update:modelValue', newPage);
      this.$emit('change', newPage);
    },
  },
};
</script>

<style scoped>
.pagination-wrapper {
  display: flex;
  justify-content: flex-end;
  margin-top: 1rem;
}

/* ✅ ปุ่ม Prev/Next */
:deep(.el-pagination button) {
  background: transparent !important;
  border: none !important;
  transition:
    transform 0.2s ease,
    color 0.2s ease;
  cursor: pointer;
}

/* ✅ Hover ได้เฉพาะไม่ disabled */
:deep(.el-pagination button:not(:disabled):hover) {
  color: var(--primary-color) !important;
  transform: scale(1.5);
}

/* ✅ ปุ่ม First/Last (disabled arrow) */
:deep(.el-pagination .btn-prev .is-first),
:deep(.el-pagination .btn-next .is-last) {
  opacity: 0.3;
  pointer-events: none;
  transform: none !important;
}

/* ✅ ปุ่มเลข */
:deep(.el-pagination .el-pager li) {
  background: transparent !important;
  border: none !important;
  color: black !important;
  transition: transform 0.2s ease;
  cursor: pointer;
}

/* ✅ Hover เลข */
:deep(.el-pagination .el-pager li:not(.is-active):hover) {
  color: var(--primary-color) !important;
  transform: scale(1.2);
}

/* ✅ Active */
:deep(.el-pagination .el-pager li.is-active) {
  background: var(--primary-color) !important;
  color: var(--septenary-color) !important;
  border-radius: 5px;
  transform: none !important;
  cursor: default;
}
</style>
