<template>
  <div class="contain-wrapper">
    <div class="header">
      <h2>Sensors Management</h2>
      <div>
        <button
          v-if="equipmentFilter.active"
          class="reset-btn"
          @click="resetEquipmentFilter"
        >
          Reset
        </button>
        <el-button
          class="header-btn"
          color="var(--primary-color)"
          @click="openFilterModal"
        >
          <div class="header-btn-content">
            <span
              class="material-symbols-rounded"
              :class="{ isFilled: equipmentFilter.active }"
            >
              filter_alt
            </span>
            <span v-if="!isMobile">Filter</span>
          </div>
        </el-button>
        <el-button
          class="header-btn"
          color="var(--primary-color)"
          @click="openAddModal"
        >
          <div class="header-btn-content">
            <span class="material-symbols-rounded"> add_box </span>
            <span v-if="!isMobile">Add</span>
          </div>
        </el-button>
      </div>
    </div>

    <!-- Add Modal -->
    <BaseModal
      :visible="showAddModal"
      title="Add Equipment"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      :width="'40%'"
      @update:visible="showAddModal = $event"
      @confirm="handleAddEquipment"
    >
      <template #footer>
        <el-button text @click="showAddModal = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="handleAddEquipment"
          >Add</el-button
        >
      </template>
    </BaseModal>

    <!-- Filter Modal -->
    <BaseModal
      :visible="showFilterModal"
      title="Manage Filter"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @update:visible="showFilterModal = $event"
      @confirm="applyEquipmentFilter"
    >
      <div class="filter-wrapper">
        <!-- Search -->
        <el-input
          v-model="searchKeywordTemp"
          placeholder="Search by keyword..."
          clearable
          style="width: 100%; margin-bottom: 1rem"
        />

        <!-- Equipment Type Filter -->
        <el-select
          v-model="equipmentTypeTemp"
          multiple
          clearable
          placeholder="Equipment Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in equipmentTypeOptions"
            :key="item"
            :label="item"
            :value="item"
          />
        </el-select>

        <!-- Room Filter -->
        <el-select
          v-model="roomTemp"
          multiple
          clearable
          placeholder="Room"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in roomOptions"
            :key="item"
            :label="item"
            :value="item"
          />
        </el-select>

        <!-- Floor Filter -->
        <el-select
          v-model="floorTemp"
          multiple
          clearable
          placeholder="Floor"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in floorOptions"
            :key="item"
            :label="item"
            :value="item"
          />
        </el-select>

        <!-- Status Filter -->
        <el-select
          v-model="statusTemp"
          multiple
          clearable
          placeholder="Status"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in statusOptions"
            :key="item"
            :label="item"
            :value="item"
          />
        </el-select>
      </div>

      <template #footer>
        <el-button text @click="showFilterModal = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="applyEquipmentFilter"
          >Apply</el-button
        >
      </template>
    </BaseModal>

    <div class="main-contain">
      <!-- Desktop table -->
      <el-table v-if="!isMobile" ref="tableRef" :data="paginatedData" stripe>
        <el-table-column
          prop="equipmentName"
          label="Eqpt. Name"
          min-width="150"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="equipmentType"
          label="Eqpt. Type"
          width="150"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag style="width: 5rem">
              {{ scope.row.equipmentType }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="room"
          label="Room"
          min-width="100"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="floor"
          label="Floor"
          min-width="80"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag type="info" effect="plain" round style="width: 2rem">
              {{ scope.row.floor }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="ip_address"
          label="IP Address"
          min-width="100"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="unit_id"
          label="Unit ID"
          min-width="100"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="status"
          label="Status"
          width="130"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag
              :type="scope.row.status === 'Active' ? 'success' : 'info'"
              style="width: 5rem"
            >
              {{ scope.row.status }}
            </el-tag>
          </template>
        </el-table-column>
      </el-table>

      <!-- Mobile Card -->
      <GridLayout
        v-if="isMobile"
        v-model:layout="layout"
        :is-draggable="false"
        :is-resizable="false"
        :vertical-compact="true"
        :use-css-transforms="true"
        :row-height="18"
        responsive
      >
        <template #item="{ item }">
          <div class="manage-card">
            <!-- Header -->
            <div class="card-header">
              <el-tag size="small">{{ item.data.equipmentType }}</el-tag>
              <el-tag
                :type="item.data.status === 'Active' ? 'success' : 'info'"
                size="small"
              >
                {{ item.data.status }}
              </el-tag>
            </div>

            <!-- Info rows -->
            <div class="eqpt-info">
              <span class="label">Eqpt. Name:</span>
              <span class="value">{{ item.data.equipmentName }}</span>
            </div>

            <div class="eqpt-info">
              <span class="label">IP Address:</span>
              <span class="value">{{ item.data.ip_address }}</span>
            </div>

            <div class="eqpt-info">
              <span class="label">Unit ID:</span>
              <span class="value">{{ item.data.unit_id }}</span>
            </div>

            <!-- Room info -->
            <div class="room">
              <el-tag type="info" effect="plain" round size="small">
                {{ item.data.floor }}
              </el-tag>
              <span>{{ item.data.room }}</span>
            </div>
          </div>
        </template>
      </GridLayout>

      <BasePagination
        v-model="currentPage"
        :page-size="pageSize"
        :total="totalItems"
      />
    </div>
  </div>
</template>

<script>
import { mapState } from 'pinia';
import { useUiStore } from '../../store/ui';
import { useSensorStore } from '../../store/sensor';

import { GridLayout } from 'grid-layout-plus';

import BaseModal from '../../components/molecules/BaseModal.vue';
import BasePagination from '../../components/molecules/BasePagination.vue';

import { ElTable, ElTableColumn, ElTag, ElButton } from 'element-plus';
import { mapActions } from 'pinia';

export default {
  name: 'SensorManagePage',
  components: {
    ElTable,
    ElTableColumn,
    ElTag,
    ElButton,
    BaseModal,
    BasePagination,
    GridLayout,
  },
  data() {
    return {
      currentPage: 1,
      pageSize: 15,
      showAddModal: false,
      showFilterModal: false,
      searchKeywordTemp: '',
      equipmentTypeTemp: [],
      roomTemp: [],
      floorTemp: [],
      statusTemp: [],
      layout: [],
      equipmentTypeOptions: ['Air Cond.', 'CCTV', 'Electricity'],
      statusOptions: ['Active', 'Inactive'],
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useSensorStore, [
      'filteredEquipmentData',
      'equipmentFilter',
      'roomOptions',
      'floorOptions',
    ]),
    totalItems() {
      return this.filteredEquipmentData.length;
    },
    paginatedData() {
      const start = (this.currentPage - 1) * this.pageSize;
      const end = this.currentPage * this.pageSize;
      return this.filteredEquipmentData.slice(start, end);
    },
  },
  watch: {
    filteredEquipmentData() {
      this.currentPage = 1;
    },
    paginatedData: {
      immediate: true,
      flush: 'post',
      handler(newData) {
        let y = 0;
        this.layout = newData.map((row, index) => {
          const h = 6;
          const item = {
            x: 0,
            y,
            w: 4,
            h,
            i: String(index),
            data: row,
          };
          y += h;
          return item;
        });
      },
    },
    isMobile(newVal) {
      this.$nextTick(() => {
        if (newVal) {
          let y = 0;
          this.layout = this.paginatedData.map((row, index) => {
            const h = 6;
            const item = {
              x: 0,
              y,
              w: 4,
              h,
              i: String(index),
              data: row,
            };
            y += h;
            return item;
          });
        } else {
          this.layout = [];
        }
      });
    },
  },
  async mounted() {
    await this.fetchEquipments();
  },
  methods: {
    ...mapActions(useSensorStore, [
      'fetchEquipments',
      'applyFilters',
      'resetFilters',
    ]),
    openAddModal() {
      this.showAddModal = true;
    },
    handleAddEquipment() {},
    openFilterModal() {
      this.searchKeywordTemp = this.equipmentFilter.searchKeyword;
      this.equipmentTypeTemp = [...this.equipmentFilter.equipmentType];
      this.roomTemp = [...this.equipmentFilter.room];
      this.floorTemp = [...this.equipmentFilter.floor];
      this.statusTemp = [...this.equipmentFilter.status];
      this.showFilterModal = true;
    },
    applyEquipmentFilter() {
      this.applyFilters(
        {
          searchKeyword: this.searchKeywordTemp,
          equipmentTypeFilter: this.equipmentTypeTemp,
          roomFilter: this.roomTemp,
          floorFilter: this.floorTemp,
          statusFilter: this.statusTemp,
        },
        'equipment',
      );

      this.showFilterModal = false;
    },
    resetEquipmentFilter() {
      this.resetFilters('equipment');

      this.searchKeywordTemp = '';
      this.equipmentTypeTemp = [];
      this.roomTemp = [];
      this.floorTemp = [];
      this.statusTemp = [];

      if (!this.isMobile) this.$refs.tableRef.clearFilter();
    },
  },
};
</script>

<style scoped>
.contain-wrapper {
  display: flex;
  flex-direction: column;
}

.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.5rem;
  margin-bottom: clamp(0.1rem, 1vw, 1rem);
}

.header h2 {
  color: var(--primary-color);
  font-size: clamp(1.4rem, 2vw, 1.8rem);
}

.main-contain {
  gap: 2rem;
}

.reset-btn {
  color: #aaa;
  background: none;
  border: none;
  text-decoration: underline;
  margin: 0 0.5rem;
  cursor: pointer;
}

.reset-btn:hover {
  color: #f56c6c;
}

.header-btn {
  border-radius: 5px !important;
  padding: clamp(1.2rem, 2vw, 1.4rem) clamp(0.8rem, 2vw, 1rem) !important;
}

.header-btn-content {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.header-btn .material-symbols-rounded {
  font-variation-settings:
    'FILL' 0,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
  font-size: 1.5rem;
  color: var(--septenary-color);
}

.header-btn .material-symbols-rounded.isFilled {
  font-variation-settings:
    'FILL' 1,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
}

.header-btn span {
  font-size: 1rem;
  font-weight: 600;
}

.filter-wrapper {
  margin: 0.5rem;
}

.manage-card {
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
  padding: 0.7rem;
  font-size: 0.9rem;
  background-color: white;
  border-radius: 5px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.08);
  transition: all 0.25s ease-in-out;
}

.manage-card .card-header {
  display: flex;
  justify-content: space-between;
}

.manage-card .eqpt-info {
  display: flex;
  justify-content: space-between;
  width: 100%;
}

.manage-card .label {
  font-weight: 700;
}

.manage-card .value {
  width: 65%;
  display: flex;
  justify-content: flex-start;
}

.manage-card .room {
  display: flex;
  justify-content: flex-end;
  gap: 0.5rem;
}

@media (max-width: 768px) {
  .header {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.6rem;
  }

  .header > div {
    display: flex;
    flex-wrap: wrap;
    justify-content: flex-end;
    width: 100%;
  }
}
</style>
