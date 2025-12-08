<template>
  <div class="content-wrapper">
    <div class="header">
      <h2>Racks Management</h2>
      <div>
        <button
          v-if="rackFilter.active"
          class="reset-btn"
          @click="resetRackFilter"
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
              :class="{ isFilled: rackFilter.active }"
            >
              filter_alt
            </span>
            <span v-if="!isMobile">Filter</span>
          </div>
        </el-button>
        <el-button
          class="header-btn"
          color="var(--primary-color)"
          @click="openAddRackModal"
        >
          <div class="header-btn-content">
            <span
              class="material-symbols-rounded"
              :class="{ isFilled: rackFilter.active }"
            >
              add_box
            </span>
            <span v-if="!isMobile">Add</span>
          </div>
        </el-button>
      </div>
    </div>

    <!-- Filter Modal -->
    <BaseModal
      :visible="showFilter"
      title="Racks Filter"
      :width="'40%'"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @update:visible="showFilter = $event"
      @confirm="applyRackFilter"
    >
      <div class="modal-content-wrapper">
        <!-- Search -->
        <el-input
          v-model="rackFilterTemp.searchKeywordTemp"
          placeholder="Search by keyword..."
          clearable
          style="width: 100%; margin-bottom: 1rem"
        />

        <!-- Room Filter -->
        <el-select
          v-model="rackFilterTemp.roomTemp"
          multiple
          clearable
          placeholder="Room"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in roomOptions"
            :key="item.id"
            :label="item.room_name"
            :value="item.room_name"
          />
        </el-select>

        <!-- Floor Filter -->
        <el-select
          v-model="rackFilterTemp.floorTemp"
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

        <!-- Bandwidth Package Filter -->
        <el-select
          v-model="rackFilterTemp.bandwidthPackageTemp"
          multiple
          clearable
          filterable
          placeholder="Bandwidth Package"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option-group
            v-for="group in groupedBandwidthPackageOptions"
            :key="group.label"
            :label="group.label"
          >
            <el-option
              v-for="item in group.options"
              :key="item.id"
              :label="item.label"
              :value="item.value"
            />
          </el-option-group>
        </el-select>

        <!-- Colocation Package Filter -->
        <el-select
          v-model="rackFilterTemp.colocationPackageTemp"
          multiple
          clearable
          filterable
          placeholder="Colocation Package"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in packages.current_draw_cap_package"
            :key="item.id"
            :label="item.package_name"
            :value="item.package_name"
          />
        </el-select>

        <!-- Service Type Filter -->
        <el-select
          v-model="rackFilterTemp.serviceTypeTemp"
          multiple
          clearable
          placeholder="Service Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in packages.service_types"
            :key="item.id"
            :label="`${item.type_name} (${item.unit})`"
            :value="item.id"
          />
        </el-select>
      </div>

      <template #footer>
        <el-button text @click="showFilter = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="applyRackFilter"
          >Apply</el-button
        >
      </template>
    </BaseModal>

    <!-- Edit Modal -->
    <BaseModal
      :visible="showEditModal"
      title="Edit Rack"
      :width="'40%'"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      :is-delete-btn="true"
      @confirm-delete="handleDeleteRack"
      @update:visible="showEditModal = $event"
      @confirm="handleSaveRackEdit"
    >
      <div class="modal-content-wrapper">
        <el-form
          ref="editRackForm"
          :model="editRackForm"
          :rules="editRackRules"
          label-position="top"
        >
          <el-form-item label="Rack Name" prop="rack_name">
            <el-input v-model="editRackForm.rack_name" />
          </el-form-item>

          <el-form-item label="Client" prop="user_id">
            <el-select
              v-model="editRackForm.user_id"
              placeholder="Select Client"
              filterable
            >
              <el-option
                v-for="u in clientOptions"
                :key="u.id"
                :label="u.name"
                :value="u.id"
              />
            </el-select>
          </el-form-item>

          <el-form-item label="Room" prop="room_id">
            <el-select
              v-model="editRackForm.room_id"
              placeholder="Select Room"
              filterable
            >
              <el-option
                v-for="r in roomOptions"
                :key="r.id"
                :label="`${r.room_name} (Floor ${r.floor})`"
                :value="r.id"
              />
            </el-select>
          </el-form-item>

          <el-form-item label="Bandwidth Package">
            <el-input v-model="editRackForm.bandwidth_package_name" disabled />
          </el-form-item>

          <el-form-item label="Colocation Package">
            <el-input v-model="editRackForm.colocation_package_name" disabled />
          </el-form-item>
        </el-form>
      </div>

      <template #footer>
        <el-button text @click="showEditModal = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="handleSaveRackEdit">
          Save
        </el-button>
      </template>
    </BaseModal>

    <!-- Add Rack Modal -->
    <BaseModal
      :visible="showAddRackModal"
      title="Add Rack"
      :width="'40%'"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @update:visible="showAddRackModal = $event"
      @confirm="handleSaveRackAdd"
    >
      <div class="modal-content-wrapper">
        <el-form
          ref="addRackForm"
          :model="addRackForm"
          :rules="addRackRules"
          label-position="top"
        >
          <el-form-item label="Rack Name" prop="rack_name">
            <el-input v-model="addRackForm.rack_name" placeholder="Rack Name" />
          </el-form-item>

          <el-form-item label="Room" prop="room_id">
            <el-select
              v-model="addRackForm.room_id"
              placeholder="Select Room"
              filterable
            >
              <el-option
                v-for="r in roomOptions"
                :key="r.id"
                :label="`${r.room_name} (Floor ${r.floor})`"
                :value="r.id"
              />
            </el-select>
          </el-form-item>

          <el-form-item label="Client" prop="user_id">
            <el-select
              v-model="addRackForm.user_id"
              placeholder="Select Client"
              clearable
              filterable
            >
              <el-option
                v-for="u in clientOptions"
                :key="u.id"
                :label="u.name"
                :value="u.id"
              />
            </el-select>
          </el-form-item>

          <el-form-item label="Bandwidth Package (Optional)">
            <el-select
              v-model="addRackForm.bandwidth_package_id"
              placeholder="Select Bandwidth Package"
              clearable
              filterable
            >
              <el-option-group
                v-for="group in groupedBandwidthPackageOptions"
                :key="group.label"
                :label="group.label"
              >
                <el-option
                  v-for="item in group.options"
                  :key="item.id"
                  :label="item.label"
                  :value="item.id"
                />
              </el-option-group>
            </el-select>
          </el-form-item>

          <el-form-item label="Colocation Package (Optional)">
            <el-select
              v-model="addRackForm.current_draw_cap_id"
              placeholder="Select Colocation Package"
              clearable
              filterable
            >
              <el-option
                v-for="p in packages.current_draw_cap_package"
                :key="p.id"
                :label="p.package_name"
                :value="p.id"
              />
            </el-select>
          </el-form-item>
        </el-form>
      </div>

      <template #footer>
        <el-button text @click="showAddRackModal = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="handleSaveRackAdd">
          Save
        </el-button>
      </template>
    </BaseModal>

    <div class="main-contain">
      <!-- Desktop table -->
      <el-table
        v-if="!isMobile"
        ref="tableRef"
        :data="paginatedData"
        stripe
        highlight-current-row
        :row-class-name="getRowClass"
        @row-click="handleRowClick"
      >
        <!-- Rack -->
        <el-table-column
          prop="rack_name"
          label="Rack Name"
          width="200"
          show-overflow-tooltip
          sortable
        />

        <!-- Room -->
        <el-table-column
          prop="room_name"
          label="Room"
          min-width="120"
          show-overflow-tooltip
          sortable
        />

        <!-- Floor -->
        <el-table-column
          prop="floor"
          label="Floor"
          min-width="80"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag type="info" effect="plain" round style="width: 3rem">
              {{ scope.row.floor }}
            </el-tag>
          </template>
        </el-table-column>

        <!-- Client Name -->
        <el-table-column
          prop="client_name"
          label="Client Name"
          min-width="200"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            {{ scope.row.client_name || 'N/A' }}
          </template>
        </el-table-column>

        <!-- Bandwidth Package -->
        <el-table-column
          prop="bandwidth_package.package_name"
          label="Bandwidth Package"
          min-width="240"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <div v-if="scope.row.bandwidth_package">
              <div class="pkg-name">
                {{ scope.row.bandwidth_package.package_name }}
              </div>
              <div class="pkg-sub">
                {{ scope.row.bandwidth_package.package_value }}
                {{ scope.row.bandwidth_package.service_type_unit }}
                · ฿{{
                  scope.row.bandwidth_package.package_price.toLocaleString()
                }}
              </div>
            </div>
            <span v-else>-</span>
          </template>
        </el-table-column>

        <!-- Colocation Package -->
        <el-table-column
          prop="colocation_package.package_name"
          label="Colocation Package"
          min-width="240"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <div v-if="scope.row.colocation_package">
              <div class="pkg-name">
                {{ scope.row.colocation_package.package_name }}
              </div>
              <div class="pkg-sub">
                {{ scope.row.colocation_package.package_value }}
                {{ scope.row.colocation_package.service_type_unit }}
                · ฿{{
                  scope.row.colocation_package.package_price.toLocaleString()
                }}
              </div>
            </div>
            <span v-else>-</span>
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
        :row-height="20"
        responsive
      >
        <template #item="{ item }">
          <div class="rack-card" @click="handleRowClick(item.data)">
            <!-- Header -->
            <div class="rack-header">
              <strong>{{ item.data.rack_name }}</strong>
              <span class="floor-chip">Floor {{ item.data.floor }}</span>
            </div>

            <!-- Room -->
            <div class="rack-row">
              <span class="label">Room</span>
              <span class="value">{{ item.data.room_name }}</span>
            </div>

            <!-- Client -->
            <div class="rack-row">
              <span class="label">Client</span>
              <span class="value">{{ item.data.client_name || 'N/A' }}</span>
            </div>

            <div class="divider" />

            <!-- Bandwidth Package -->
            <div class="pkg-block">
              <!-- Bandwidth -->
              <div>
                <div class="pkg-title">Bandwidth Package</div>
                <div v-if="item.data.bandwidth_package" class="pkg-content">
                  <div class="pkg-name">
                    {{ item.data.bandwidth_package.package_name }}
                  </div>
                  <div class="pkg-sub">
                    {{ item.data.bandwidth_package.package_value }}
                    {{ item.data.bandwidth_package.service_type_unit }}
                    • ฿{{
                      item.data.bandwidth_package.package_price.toLocaleString()
                    }}
                  </div>
                </div>
                <div v-else class="pkg-empty">-</div>
              </div>

              <!-- Colocation -->
              <div>
                <div class="pkg-title">Colocation Package</div>
                <div v-if="item.data.colocation_package" class="pkg-content">
                  <div class="pkg-name">
                    {{ item.data.colocation_package.package_name }}
                  </div>
                  <div class="pkg-sub">
                    {{ item.data.colocation_package.package_value }}
                    {{ item.data.colocation_package.service_type_unit }}
                    • ฿{{
                      item.data.colocation_package.package_price.toLocaleString()
                    }}
                  </div>
                </div>
                <div v-else class="pkg-empty">-</div>
              </div>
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
import { formatDateTime } from '../../utils/dateFormat';

import { mapState } from 'pinia';
import { useUiStore } from '../../store/ui';
import { useSelfServiceStore } from '../../store/selfService';

import { GridLayout } from 'grid-layout-plus';

import BaseModal from '../../components/molecules/BaseModal.vue';
import BasePagination from '../../components/molecules/BasePagination.vue';

import {
  ElTable,
  ElTableColumn,
  ElTag,
  ElButton,
  ElSelect,
  ElOption,
  ElInput,
  ElForm,
  ElFormItem,
} from 'element-plus';
import { mapActions } from 'pinia';
import { nextTick } from 'vue';

export default {
  name: 'SensorEventsPage',
  components: {
    ElTable,
    ElTableColumn,
    ElTag,
    ElButton,
    ElSelect,
    ElOption,
    ElInput,
    ElForm,
    ElFormItem,
    BaseModal,
    BasePagination,
    GridLayout,
  },
  data() {
    return {
      currentPage: 1,
      pageSize: 17,
      showFilter: false,
      rackFilterTemp: {
        searchKeywordTemp: '',
        roomTemp: [],
        floorTemp: [],
        bandwidthPackageTemp: [],
        colocationPackageTemp: [],
        serviceTypeTemp: [],
      },
      layout: [],
      currentRowId: null,
      selectedRack: null,
      showEditModal: false,
      editRackForm: {
        id: '',
        rack_name: '',
        user_id: '',
        room_id: '',
        client_name: '',
        bandwidth_package_name: '',
        colocation_package_name: '',
      },
      editRackRules: {
        rack_name: [
          { required: true, message: 'Rack name is required', trigger: 'blur' },
        ],
        user_id: [
          { required: true, message: 'Client is required', trigger: 'change' },
        ],
        room_id: [
          { required: true, message: 'Room is required', trigger: 'change' },
        ],
      },
      showAddRackModal: false,
      addRackForm: {
        rack_name: '',
        user_id: null,
        room_id: '',
        bandwidth_package_id: null,
        current_draw_cap_id: null,
      },
      addRackRules: {
        rack_name: [
          { required: true, message: 'Rack name is required', trigger: 'blur' },
        ],
        room_id: [
          { required: true, message: 'Room is required', trigger: 'blur' },
        ],
        user_id: [
          {
            required: true,
            message: 'Client is required',
            trigger: 'blur',
          },
        ],
      },
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useSelfServiceStore, [
      'filteredRackData',
      'rackFilter',
      'roomOptions',
      'floorOptions',
      'groupedBandwidthPackageOptions',
      'clientOptions',
      'packages',
    ]),
    totalItems() {
      return this.filteredRackData.length;
    },
    paginatedData() {
      const start = (this.currentPage - 1) * this.pageSize;
      const end = this.currentPage * this.pageSize;
      return this.filteredRackData.slice(start, end);
    },
  },
  watch: {
    filteredRackData() {
      this.currentPage = 1;
    },
    paginatedData: {
      immediate: true,
      flush: 'post',
      handler(newData) {
        let y = 0;
        const FIXED_H = 8; // ✅ ค่าที่พอดีจาก UI ที่คุณใช้จริง

        this.layout = newData.map((row, index) => {
          const item = {
            x: 0,
            y,
            w: 4,
            h: FIXED_H, // ✅ fix ตายตัว
            i: String(index),
            data: row,
          };

          y += FIXED_H;
          return item;
        });
      },
    },
  },
  async mounted() {
    this.preloadSelfServiceRackData();
    this.resetFilters('rack');
  },
  methods: {
    ...mapActions(useSelfServiceStore, [
      'preloadSelfServiceRackData',
      'applyFilters',
      'resetFilters',
      'editRack',
      'deleteRack',
      'addRack',
    ]),
    formatDateTime,
    openFilterModal() {
      this.rackFilterTemp.searchKeywordTemp = this.rackFilter.searchKeyword;
      this.rackFilterTemp.roomTemp = [...this.rackFilter.room];
      this.rackFilterTemp.floorTemp = [...this.rackFilter.floor];
      this.rackFilterTemp.bandwidthPackageTemp = [
        ...this.rackFilter.bandwidth_package,
      ];
      this.rackFilterTemp.colocationPackageTemp = [
        ...this.rackFilter.colocation_package,
      ];
      this.rackFilterTemp.serviceTypeTemp = [...this.rackFilter.service_type];

      this.showFilter = true;
    },
    applyRackFilter() {
      this.applyFilters(this.rackFilterTemp, 'rack');

      this.showFilter = false;
    },
    resetRackFilter() {
      this.resetFilters('rack');

      this.rackFilterTemp.searchKeywordTemp = '';
      this.rackFilterTemp.roomTemp = [];
      this.rackFilterTemp.floorTemp = [];
      this.rackFilterTemp.bandwidthPackageTemp = [];
      this.rackFilterTemp.colocationPackageTemp = [];
      this.rackFilterTemp.serviceTypeTemp = [];

      if (!this.isMobile) this.$refs.tableRef.clearFilter();
    },
    getRowClass({ row }) {
      let cls = 'set-height';

      if (row.id === this.currentRowId) {
        cls += ' is-selected';
      }

      // if (this.realtimeQueue.includes(row.id)) {
      //   cls += ' row-flash';
      // }

      return cls;
    },
    handleRowClick(row) {
      this.selectedRack = row;
      this.currentRowId = row.id;
      nextTick(() => {
        this.openRackEditModal(row);
      });
    },
    openRackEditModal(row) {
      this.editRackForm = {
        id: row.id,
        rack_name: row.rack_name,
        user_id: row.client_id,
        room_id: row.room_id,
        bandwidth_package_name: row.bandwidth_package?.package_name || '-',
        colocation_package_name: row.colocation_package?.package_name || '-',
      };

      this.showEditModal = true;

      this.$nextTick(() => {
        this.$refs.editRackForm?.clearValidate();
      });
    },
    async handleSaveRackEdit() {
      this.$refs.editRackForm.validate(async (valid) => {
        if (!valid) return;

        const payload = {
          id: this.editRackForm.id,
          rack_name: this.editRackForm.rack_name,
          user_id: this.editRackForm.user_id,
          room_id: this.editRackForm.room_id,
        };

        try {
          await this.editRack(payload);
          this.showEditModal = false;
        } catch (err) {
          console.error(err);
        }
      });
    },
    async handleDeleteRack() {
      try {
        await this.deleteRack(this.editRackForm.id);
        this.showEditModal = false;
      } catch (err) {
        console.error(err);
      }
    },
    openAddRackModal() {
      this.addRackForm = {
        rack_name: '',
        user_id: null,
        room_id: '',
        bandwidth_package_id: null,
        current_draw_cap_id: null,
      };

      this.showAddRackModal = true;

      this.$nextTick(() => {
        this.$refs.addRackForm?.clearValidate();
      });
    },
    async handleSaveRackAdd() {
      this.$refs.addRackForm.validate(async (valid) => {
        if (!valid) return;

        const payload = {
          rack_name: this.addRackForm.rack_name,
          user_id: this.addRackForm.user_id,
          room_id: this.addRackForm.room_id,
          bandwidth_package_id: this.addRackForm.bandwidth_package_id,
          current_draw_cap_id: this.addRackForm.current_draw_cap_id,
        };

        try {
          await this.addRack(payload);
          this.showAddRackModal = false;
        } catch (err) {
          console.error(err);
        }
      });
    },
  },
};
</script>

<style scoped>
.content-wrapper {
  display: flex;
  flex-direction: column;
}

.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.5rem 0.5rem 0 0.5rem;
  margin-bottom: clamp(0.1rem, 1vw, 0.5rem);
}

.header h2 {
  color: var(--primary-color);
  font-size: clamp(1.4rem, 2vw, 1.8rem);
}

.main-contain {
  display: flex;
  flex-direction: column;
}

.reset-btn {
  color: #aaa;
  background: none;
  border: none;
  margin: 0 0.5rem;
  cursor: pointer;
}
.reset-btn:hover {
  color: var(--danger-color);
  text-decoration: underline;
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

.modal-content-wrapper {
  display: flex;
  flex-direction: column;
  margin: 0.5rem;
}

:deep(.el-table__body tr:hover > td) {
  background-color: var(--septenary-color) !important;
  cursor: pointer;
}
:deep(.el-table__body tr.set-height > td) {
  height: 4rem;
}
:deep(.el-table__body tr.is-selected > td) {
  background-color: #e6f0ff !important;
  transition: background-color 0.25s ease;
}

:deep(.row-flash > td) {
  animation: flashRow 1.5s ease-in-out;
}

@keyframes flashRow {
  0% {
    background-color: #d6f2ff;
    transform: translateX(10px);
    opacity: 0;
  }
  30% {
    opacity: 1;
  }
  100% {
    background-color: transparent;
    transform: translateX(0);
  }
}

.flash {
  animation: flashCard 2.5s ease-out;
}

@keyframes flashCard {
  0% {
    background-color: #d6f2ff;
    transform: translateX(10px) scale(1.02);
    opacity: 0;
  }
  30% {
    opacity: 1;
  }
  100% {
    background-color: white;
    transform: translateX(0) scale(1);
  }
}

.rack-card {
  background: #ffffff;
  border-radius: 10px;
  padding: 14px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.06);

  /* ✅ ล็อกขนาด card คงที่ */
  height: 220px;
  min-height: 220px;
  max-height: 290px;

  display: flex;
  flex-direction: column;
  gap: 6px;

  overflow: hidden; /* ✅ กัน content ดัน card */
}

/* -------------------- HEADER -------------------- */
.rack-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 6px;
  font-size: 1rem;
  font-weight: 700;
  color: var(--primary-color);
}

.floor-chip {
  background: #f1f5f9;
  padding: 2px 10px;
  border-radius: 20px;
  font-size: 0.75rem;
  color: #334155;
  white-space: nowrap;
}

/* -------------------- BASIC INFO -------------------- */
.rack-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 0.85rem;
  margin-top: 4px;
}

.rack-row .label {
  color: #64748b;
  font-weight: 500;
}

.rack-row .value {
  font-weight: 600;
  color: #0f172a;
}

/* -------------------- DIVIDER -------------------- */
.divider {
  height: 1px;
  background: #e5e7eb;
  margin: 8px 0;
  flex-shrink: 0;
}

/* -------------------- PACKAGE BLOCK -------------------- */
.pkg-block {
  margin-top: 6px;
  display: grid;
  grid-template-columns: 1fr 1fr; /* ✅ ซ้าย-ขวาเท่ากัน */
  gap: 12px;
}

.pkg-title {
  font-size: 0.8rem;
  color: #64748b;
  margin-bottom: 2px;
}

.pkg-content {
  font-size: 0.85rem;
  line-height: 1.2;
}

.pkg-name {
  font-weight: 600;
  color: #1e293b;
}

.pkg-sub {
  font-size: 0.8rem;
  color: #475569;
}

.pkg-empty {
  font-size: 0.8rem;
  color: #94a3b8;
  font-style: italic;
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
