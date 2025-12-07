<template>
  <div class="content-wrapper">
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
      title="New Equipment"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      :width="'40%'"
      @update:visible="showAddModal = $event"
      @confirm="handleAddEquipment"
    >
      <el-form
        ref="addEquipmentForm"
        :model="equipmentForm"
        :rules="addEquipmentRules"
        label-position="top"
        :scroll-to-error="true"
        class="modal-content-wrapper"
      >
        <!-- Equipment -->
        <div class="equipment-section">
          <!-- Equipment Name -->
          <el-form-item label="Equipment Name" prop="equipment_name">
            <el-input
              v-model="equipmentForm.equipment_name"
              placeholder="Equipment Name"
              clearable
            />
          </el-form-item>

          <!-- Room + Equipment Type -->
          <div class="form-row">
            <el-form-item label="Room" prop="room_id" class="form-col">
              <el-select
                v-model="equipmentForm.room_id"
                placeholder="Select Room"
                clearable
              >
                <el-option
                  v-for="item in roomOptions"
                  :key="item.id"
                  :label="`${item.room_name}, ${item.floor}`"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>

            <el-form-item
              label="Equipment Type"
              prop="equipment_type_id"
              class="form-col"
            >
              <el-select
                v-model="equipmentForm.equipment_type_id"
                placeholder="Select Equipment Type"
                clearable
              >
                <el-option
                  v-for="item in equipmentTypeOptions"
                  :key="item.id"
                  :label="item.type_name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </div>

          <!-- IP Address + Unit ID -->
          <div class="form-row">
            <el-form-item label="IP Address" prop="ip_address" class="form-col">
              <el-input
                v-model="equipmentForm.ip_address"
                placeholder="e.g. 192.168.1.10"
                clearable
              />
            </el-form-item>

            <el-form-item label="Unit ID" prop="unit_id" class="form-col">
              <el-input
                v-model="equipmentForm.unit_id"
                :disabled="hasUnitId"
                placeholder="e.g. 11"
                clearable
              />
            </el-form-item>
          </div>
        </div>

        <!-- Sensors -->
        <template v-if="showSensorForm">
          <div
            class="sensor-section"
            :class="[{ 'has-bottom-shadow': hasSensorBottomShadow }]"
          >
            <div class="sensor-header" :class="{ shadow: hasSensorTopShadow }">
              <h3 style="color: var(--primary-color)">Add Sensor</h3>
              <el-button
                v-if="showSensorForm.type_name.toLowerCase() !== 'cctv'"
                class="icon-btn"
                type="primary"
                text
                @click="addSensor"
              >
                <span class="material-symbols-rounded">add_box</span>
              </el-button>
            </div>

            <el-scrollbar
              ref="sensorScroll"
              class="sensor-scroll"
              style="margin-top: 0"
              max-height="273px"
              @scroll="handleSensorScroll"
              @end-reached="handleEndReached"
            >
              <div
                v-for="(sensor, index) in equipmentForm.sensors"
                :key="sensor._uid"
                class="sensor-form-content"
              >
                <!-- Sensor Name + Type -->
                <div class="form-row">
                  <el-form-item
                    label="Sensor Type"
                    :prop="`sensors.${index}.sensor_type_id`"
                    class="form-col"
                    :rules="addEquipmentRules.sensor_type_id"
                  >
                    <el-select
                      v-if="showSensorForm.type_name.toLowerCase() !== 'cctv'"
                      v-model="sensor.sensor_type_id"
                      placeholder="Sensor Type"
                      clearable
                      @change="handleSensorTypeChanged(sensor)"
                    >
                      <el-option
                        v-for="type in sensorTypeOptions.filter(
                          (t) => t.type_name !== 'Cam.',
                        )"
                        :key="type.id"
                        :label="type.type_name"
                        :value="type.id"
                      />
                    </el-select>
                    <el-select
                      v-else
                      v-model="sensor.sensor_type_id"
                      placeholder="Sensor Type"
                      disabled
                    >
                      <el-option
                        v-for="type in sensorTypeOptions"
                        :key="type.id"
                        :label="type.type_name"
                        :value="type.id"
                      />
                    </el-select>
                  </el-form-item>

                  <el-form-item
                    label="Sensor Name"
                    :prop="`sensors.${index}.sensor_name`"
                    class="form-col"
                    :rules="addEquipmentRules.sensor_name"
                  >
                    <el-input
                      v-model="sensor.sensor_name"
                      placeholder="Sensor Name"
                      clearable
                    />
                  </el-form-item>
                </div>

                <!-- Func Code, Register, Read Num -->
                <div
                  v-if="showSensorForm.type_name.toLowerCase() !== 'cctv'"
                  class="form-row"
                >
                  <el-form-item
                    label="Func. Code"
                    :prop="`sensors.${index}.func_code`"
                    :rules="addEquipmentRules.func_code"
                    class="fixed-input"
                  >
                    <el-input
                      v-model.number="sensor.func_code"
                      style="width: 100%"
                      placeholder="Func. Code"
                      clearable
                      @blur="validateSensorField(`sensors.${index}.func_code`)"
                    />
                  </el-form-item>

                  <el-form-item
                    label="Register"
                    :prop="`sensors.${index}.register`"
                    :rules="addEquipmentRules.register"
                    class="fixed-input"
                  >
                    <el-input
                      v-model.number="sensor.register"
                      style="width: 100%"
                      placeholder="Register"
                      clearable
                      @blur="validateSensorField(`sensors.${index}.register`)"
                    />
                  </el-form-item>

                  <el-form-item
                    label="Read Num."
                    :prop="`sensors.${index}.read_num`"
                    :rules="addEquipmentRules.read_num"
                    class="fixed-input"
                  >
                    <el-input
                      v-model.number="sensor.read_num"
                      style="width: 100%"
                      placeholder="Read Num."
                      clearable
                      @blur="validateSensorField(`sensors.${index}.read_num`)"
                    />
                  </el-form-item>
                </div>

                <!-- Config -->
                <div class="form-row">
                  <!-- Username, Password -->
                  <template
                    v-if="showSensorForm.type_name.toLowerCase() === 'cctv'"
                  >
                    <el-form-item
                      ref="configForm"
                      label="Username"
                      :prop="`sensors.${index}.config.username`"
                      :rules="addEquipmentRules.username"
                      class="form-col"
                    >
                      <el-input
                        v-model="sensor.config.username"
                        placeholder="Username"
                        clearable
                      />
                    </el-form-item>

                    <el-form-item
                      ref="configForm"
                      label="Password"
                      :prop="`sensors.${index}.config.password`"
                      :rules="addEquipmentRules.password"
                      class="form-col"
                    >
                      <el-input
                        v-model="sensor.config.password"
                        type="password"
                        show-password
                        placeholder="Password"
                        clearable
                      />
                    </el-form-item>
                  </template>

                  <!-- Threshold -->
                  <template
                    v-else-if="
                      sensor.sensor_type_id &&
                      !isPowerType(sensor.sensor_type_id)
                    "
                  >
                    <el-form-item
                      ref="configForm"
                      label="Lower Threshold"
                      :prop="`sensors.${index}.config.lower_threshold`"
                      :rules="addEquipmentRules.lower_threshold"
                      class="form-col"
                    >
                      <el-input
                        v-model.number="sensor.config.lower_threshold"
                        placeholder="e.g. 10"
                        clearable
                      />
                    </el-form-item>

                    <el-form-item
                      ref="configForm"
                      label="Upper Threshold"
                      :prop="`sensors.${index}.config.upper_threshold`"
                      :rules="addEquipmentRules.upper_threshold"
                      class="form-col"
                    >
                      <el-input
                        v-model.number="sensor.config.upper_threshold"
                        placeholder="e.g. 20"
                        clearable
                      />
                    </el-form-item>
                  </template>
                </div>

                <!-- Divider line -->
                <el-divider class="sensor-divider" content-position="center">
                  <el-button
                    v-if="equipmentForm.sensors.length > 1"
                    class="icon-btn danger"
                    type="danger"
                    text
                    @click="removeSensor(index)"
                  >
                    <span class="material-symbols-rounded">delete</span>
                  </el-button>
                </el-divider>
              </div>
            </el-scrollbar>
          </div>
        </template>
      </el-form>

      <template #footer>
        <el-button text @click="showAddModal = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="handleAddEquipment">
          Add
        </el-button>
      </template>
    </BaseModal>

    <!-- Filter Modal -->
    <BaseModal
      :visible="showFilterModal"
      title="Manage Filter"
      :width="'40%'"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @update:visible="showFilterModal = $event"
      @confirm="applyEquipmentFilter"
    >
      <div class="modal-content-wrapper">
        <!-- Search -->
        <el-input
          v-model="equipmentFilterTemp.searchKeywordTemp"
          placeholder="Search by keyword..."
          clearable
          style="width: 100%; margin-bottom: 1rem"
        />

        <!-- Equipment Type Filter -->
        <el-select
          v-model="equipmentFilterTemp.equipmentTypeTemp"
          multiple
          clearable
          placeholder="Equipment Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in equipmentTypeOptions"
            :key="item.id"
            :label="item.type_name"
            :value="item.type_name"
          />
        </el-select>

        <!-- Room Filter -->
        <el-select
          v-model="equipmentFilterTemp.roomTemp"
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
          v-model="equipmentFilterTemp.floorTemp"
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
          v-model="equipmentFilterTemp.statusTemp"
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
      <el-table
        v-if="!isMobile"
        ref="tableRef"
        :data="paginatedData"
        stripe
        highlight-current-row
        :row-class-name="getRowClass"
        @row-click="handleRowClick"
      >
        <el-table-column
          prop="equipment_name"
          label="Eqpt. Name"
          min-width="150"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="equipment_type"
          label="Eqpt. Type"
          width="150"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag
              color="#65737e"
              style="width: 5rem; border-color: transparent; color: white"
            >
              {{ scope.row.equipment_type }}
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
          <div class="manage-card" @click="handleRowClick(item.data)">
            <!-- Header -->
            <div class="card-header">
              <el-tag
                size="small"
                color="#65737e"
                style="width: 5rem; border-color: transparent; color: white"
                >{{ item.data.equipment_type }}</el-tag
              >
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
              <span class="value">{{ item.data.equipment_name }}</span>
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

import {
  ElTable,
  ElTableColumn,
  ElTag,
  ElButton,
  ElForm,
  ElSelect,
  ElOption,
  ElFormItem,
  ElInput,
  ElDivider,
  ElScrollbar,
} from 'element-plus';
import { mapActions } from 'pinia';

export default {
  name: 'SensorManagePage',
  components: {
    ElTable,
    ElTableColumn,
    ElTag,
    ElButton,
    ElForm,
    ElFormItem,
    ElInput,
    ElSelect,
    ElOption,
    ElDivider,
    ElScrollbar,
    BaseModal,
    BasePagination,
    GridLayout,
  },
  data() {
    return {
      currentPage: 1,
      pageSize: 17,
      showAddModal: false,
      showFilterModal: false,
      equipmentFilterTemp: {
        searchKeywordTemp: '',
        equipmentTypeTemp: [],
        roomTemp: [],
        floorTemp: [],
        statusTemp: [],
      },
      equipmentForm: {
        equipment_name: '',
        equipment_type_id: '',
        room_id: '',
        ip_address: '',
        unit_id: null,
        sensors: [
          {
            sensor_name: '',
            sensor_type_id: '',
            register: null,
            func_code: null,
            read_num: null,
            config: {},
          },
        ],
      },
      isPowerSensor: false,
      addEquipmentRules: {
        // --- Equipment section ---
        equipment_name: [
          {
            required: true,
            message: 'Equipment name is required',
            trigger: ['blur', 'change'],
          },
        ],
        ip_address: [
          {
            required: true,
            message: 'IP Address is required',
            trigger: ['blur', 'change'],
          },
          {
            validator: (rule, value, callback) => {
              if (!value) {
                return callback(new Error('Address is required'));
              }

              const ipWithPort =
                /^((25[0-5]|2[0-4]\d|[01]?\d\d?)\.){3}(25[0-5]|2[0-4]\d|[01]?\d\d?)(:\d{1,5})?$/;

              const hostWithPort =
                /^(localhost|(([a-zA-Z0-9-]+\.)*[a-zA-Z0-9-]+))(:(\d{1,5}))?$/;

              if (ipWithPort.test(value) || hostWithPort.test(value)) {
                callback();
              } else {
                callback(new Error('Invalid host / IP format'));
              }
            },
            trigger: ['blur', 'change'],
          },
        ],
        unit_id: [
          {
            validator: (rule, value, callback) => {
              const selectedType = this.equipmentTypeOptions.find(
                (x) => x.id === this.equipmentForm.equipment_type_id,
              );
              const isCCTV = selectedType?.type_name?.toLowerCase() === 'cctv';

              // Case 1: CCTV → skip validation
              if (isCCTV) {
                callback(); // always pass
                return;
              }

              // Case 2: Non-CCTV → must be required and numeric
              if (!value) {
                callback(new Error('Unit ID is required'));
              } else if (!/^[0-9]+$/.test(value)) {
                callback(new Error('Must be numeric'));
              } else {
                callback(); // pass validation
              }
            },
            trigger: ['blur', 'change'],
          },
        ],
        room_id: [
          {
            required: true,
            message: 'Select a room',
            trigger: ['blur', 'change'],
          },
        ],
        equipment_type_id: [
          {
            required: true,
            message: 'Select equipment type',
            trigger: ['blur', 'change'],
          },
        ],

        // --- Sensor section ---
        sensor_name: [
          {
            required: true,
            message: 'Sensor name is required',
            trigger: ['blur', 'change'],
          },
        ],
        sensor_type_id: [
          {
            required: true,
            message: 'Select sensor type',
            trigger: ['blur', 'change'],
          },
        ],
        func_code: [
          {
            required: true,
            message: 'Function code is required',
            trigger: ['blur', 'change'],
          },
          {
            pattern: /^[0-9]+$/,
            message: 'Must be numeric',
            trigger: ['blur', 'change'],
          },
        ],
        register: [
          {
            required: true,
            message: 'Register is required',
            trigger: ['blur', 'change'],
          },
          {
            pattern: /^[0-9]+$/,
            message: 'Must be numeric',
            trigger: ['blur', 'change'],
          },
        ],
        read_num: [
          {
            required: true,
            message: 'Read number is required',
            trigger: ['blur', 'change'],
          },
          {
            pattern: /^[0-9]+$/,
            message: 'Must be numeric',
            trigger: ['blur', 'change'],
          },
        ],
        lower_threshold: [
          {
            required: true,
            message: 'Lower threshold is required',
            trigger: ['blur', 'change'],
          },
          {
            type: 'number',
            message: 'Must be numeric',
            trigger: ['blur', 'change'],
          },
        ],
        upper_threshold: [
          {
            required: true,
            message: 'Upper threshold is required',
            trigger: ['blur', 'change'],
          },
          {
            type: 'number',
            message: 'Must be numeric',
            trigger: ['blur', 'change'],
          },
        ],
        username: [
          {
            required: true,
            message: 'Username is required',
            trigger: ['blur', 'change'],
          },
        ],
        password: [
          {
            required: true,
            message: 'Password is required',
            trigger: ['blur', 'change'],
          },
        ],
      },
      hasSensorTopShadow: false,
      hasSensorBottomShadow: false,
      layout: [],
      statusOptions: ['Active', 'Inactive'],
      currentRowId: null,
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useSensorStore, [
      'filteredEquipmentData',
      'equipmentFilter',
      'roomOptions',
      'floorOptions',
      'equipmentTypeOptions',
      'sensorTypeOptions',
    ]),
    totalItems() {
      return this.filteredEquipmentData.length;
    },
    paginatedData() {
      const start = (this.currentPage - 1) * this.pageSize;
      const end = this.currentPage * this.pageSize;
      return this.filteredEquipmentData.slice(start, end);
    },
    hasUnitId() {
      const selectedType = this.equipmentTypeOptions.find(
        (x) => x.id === this.equipmentForm.equipment_type_id,
      );
      return selectedType?.type_name?.toLowerCase() === 'cctv';
    },
    showSensorForm() {
      const selectedType = this.equipmentTypeOptions.find(
        (x) => x.id === this.equipmentForm.equipment_type_id,
      );
      return selectedType;
    },
  },
  watch: {
    showAddModal(newVal) {
      if (!newVal) {
        this.hasSensorTopShadow = false;
        this.hasSensorBottomShadow = false;
      }
    },
    'equipmentForm.equipment_type_id'(newVal) {
      const selectedType = this.equipmentTypeOptions.find(
        (x) => x.id === newVal,
      );

      if (selectedType?.type_name?.toLowerCase() === 'cctv') {
        this.equipmentForm.unit_id = null;
        this.$nextTick(() => {
          if (this.$refs.addEquipmentForm) {
            this.$refs.addEquipmentForm.clearValidate(['unit_id']);
          }
        });
      }
    },
    showSensorForm() {
      this.hasSensorTopShadow = false;
      this.hasSensorBottomShadow = false;

      if (!this.showSensorForm) {
        this.equipmentForm.sensors = [
          {
            sensor_name: '',
            sensor_type_id: '',
            register: null,
            func_code: null,
            read_num: null,
            config: {},
          },
        ];
        return;
      }

      const selectedType = this.showSensorForm.type_name.toLowerCase();
      const defaultConfig =
        selectedType === 'cctv'
          ? { username: '', password: '' }
          : { lower_threshold: null, upper_threshold: null };

      this.equipmentForm.sensors = [
        {
          _uid: Date.now(),
          sensor_name: '',
          sensor_type_id: '',
          register: null,
          func_code: null,
          read_num: null,
          config: defaultConfig,
        },
      ];

      if (selectedType === 'cctv') {
        const camType = this.sensorTypeOptions.find(
          (t) => t.type_name.toLowerCase() === 'cam.',
        );
        if (camType) {
          this.equipmentForm.sensors[0].sensor_type_id = camType.id;
        }
      }
    },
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
    await this.preloadSensorManageData();
    this.resetFilters('equipment');
  },
  methods: {
    ...mapActions(useSensorStore, [
      'preloadSensorManageData',
      'applyFilters',
      'resetFilters',
      'addNewEquipment',
    ]),
    // Filter
    openFilterModal() {
      this.equipmentFilterTemp.searchKeywordTemp =
        this.equipmentFilter.searchKeyword;
      this.equipmentFilterTemp.equipmentTypeTemp = [
        ...this.equipmentFilter.equipmentType,
      ];
      this.equipmentFilterTemp.roomTemp = [...this.equipmentFilter.room];
      this.equipmentFilterTemp.floorTemp = [...this.equipmentFilter.floor];
      this.equipmentFilterTemp.statusTemp = [...this.equipmentFilter.status];

      this.showFilterModal = true;
    },
    applyEquipmentFilter() {
      this.applyFilters(this.equipmentFilterTemp, 'equipment');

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
    // Add Equipment
    openAddModal() {
      this.$nextTick(() => {
        if (this.$refs.addEquipmentForm) {
          this.$refs.addEquipmentForm.resetFields();
        }
        this.hasSensorTopShadow = false;
        this.hasSensorBottomShadow = false;
      });
      this.showAddModal = true;
    },
    handleSensorScroll({ scrollTop }) {
      const wrap = this.$refs.sensorScroll?.$el.querySelector(
        '.el-scrollbar__wrap',
      );
      if (!wrap) return;

      const scrollHeight = wrap.scrollHeight;
      const clientHeight = wrap.clientHeight;
      const isScrollable = scrollHeight > clientHeight + 2;

      this.hasSensorTopShadow = isScrollable && scrollTop > 2;

      const nearBottom = scrollHeight - scrollTop - clientHeight <= 2;
      this.hasSensorBottomShadow =
        isScrollable && this.equipmentForm.sensors.length > 1 && !nearBottom;
    },
    handleEndReached(direction) {
      if (direction === 'bottom') this.hasSensorBottomShadow = false;
      if (direction === 'top') this.hasSensorTopShadow = false;
    },
    refreshScrollState() {
      const wrap = this.$refs.sensorScroll?.$el.querySelector(
        '.el-scrollbar__wrap',
      );
      if (!wrap) return;

      const scrollHeight = wrap.scrollHeight;
      const clientHeight = wrap.clientHeight;
      const isScrollable = scrollHeight > clientHeight + 2;

      this.hasSensorBottomShadow =
        isScrollable && this.equipmentForm.sensors.length > 1;
      this.hasSensorTopShadow = false;
    },
    addSensor() {
      const wrap = this.$refs.sensorScroll?.$el.querySelector(
        '.el-scrollbar__wrap',
      );
      const currentScroll = wrap ? wrap.scrollTop : 0;

      const newSensor = {
        _uid: Date.now(),
        sensor_name: '',
        sensor_type_id: null,
        func_code: null,
        register: null,
        read_num: null,
        config: { lower_threshold: null, upper_threshold: null },
      };

      if (this.showSensorForm?.type_name?.toLowerCase() === 'cctv') {
        const camType = this.sensorTypeOptions.find(
          (t) => t.type_name.toLowerCase() === 'cam.',
        );
        if (camType) {
          newSensor.sensor_type_id = camType.id;
        }
      }

      this.equipmentForm.sensors.push(newSensor);

      this.$nextTick(() => {
        if (wrap) {
          wrap.scrollTop = currentScroll;
          this.handleSensorScroll({ scrollTop: currentScroll });
        }
      });
    },
    removeSensor(index) {
      this.equipmentForm.sensors.splice(index, 1);
      this.$nextTick(() => {
        const wrap = this.$refs.sensorScroll?.$el.querySelector(
          '.el-scrollbar__wrap',
        );
        if (wrap) this.handleSensorScroll({ scrollTop: wrap.scrollTop });
      });
    },
    handleSensorTypeChanged(sensor) {
      const type = this.sensorTypeOptions.find(
        (t) => t.id === sensor.sensor_type_id,
      );
      if (!type) return;

      const typeName = type.type_name.toLowerCase();
      const isPower = typeName === 'power';

      if (isPower) {
        sensor._wasPower = true;
        sensor.config = {};
        return;
      }

      if (sensor._wasPower) {
        sensor.config = {
          lower_threshold: null,
          upper_threshold: null,
        };
        sensor._wasPower = false;
        return;
      }
    },
    isPowerType(sensorTypeId) {
      const type = this.sensorTypeOptions.find((t) => t.id === sensorTypeId);
      return type?.type_name?.toLowerCase() === 'power';
    },
    validateSensorField(field) {
      this.$refs.addEquipmentForm.validateField(field).catch(() => {});
    },
    handleAddEquipment() {
      this.$refs.addEquipmentForm.validate((valid) => {
        if (!valid) return;

        this.addNewEquipment(this.equipmentForm);
        this.showAddModal = false;
      });
    },
    // Monitor
    getRowClass({ row }) {
      return row.id === this.currentRowId ? 'is-selected' : '';
    },
    handleRowClick(row) {
      this.currentRowId = row.id;
      this.$router.push(`/sensors/manage/monitor/${row.id}`);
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
.modal-content-wrapper .equipment-section {
  display: flex;
  flex-direction: column;
}
.modal-content-wrapper .group {
  display: flex;
  justify-content: space-between;
  gap: 0.5rem;
}

.sensor-section {
  display: flex;
  flex-direction: column;
  position: relative;
  overflow: hidden;
}
.sensor-section::after {
  content: '';
  position: absolute;
  left: 0;
  right: 0;
  bottom: 0;
  pointer-events: none;
  box-shadow: 0 -1px 5px 1px rgba(0, 0, 0, 0.8);
  backdrop-filter: blur(6px);
  opacity: 0;
  background: rgba(255, 255, 255, 1);
  transition:
    opacity 0.25s ease,
    box-shadow 0.25s ease,
    backdrop-filter 0.25s ease;
}
.sensor-section.has-bottom-shadow::after {
  opacity: 1;
}
.sensor-section .group {
  display: flex;
  align-items: center;
  justify-content: center;
}
.sensor-header {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 35px;
  gap: 0.5rem;
  position: sticky;
  top: 0;
  z-index: 2;
  background-color: white;
  transition:
    box-shadow 0.25s ease,
    backdrop-filter 0.25s ease;
}
.sensor-header.shadow {
  box-shadow: 0 1px 8px 1px rgba(0, 0, 0, 0.5);
  backdrop-filter: blur(6px);
}
:deep(.sensor-scroll .el-scrollbar__wrap) {
  scroll-behavior: smooth;
}
.sensor-form-content {
  display: flex;
  flex-direction: column;
}
.sensor-divider {
  margin-top: 1rem;
  margin-bottom: 1rem;
}

:deep(.el-table__body tr:hover > td) {
  background-color: var(--septenary-color) !important;
  cursor: pointer;
}
:deep(.el-table__body tr.is-selected > td) {
  background-color: #e6f0ff !important;
  transition: background-color 0.25s ease;
}
.form-row {
  display: flex;
  gap: 0.5rem;
}
.form-col {
  flex: 1 1 48%;
}

.fixed-input {
  flex: 1 1 0;
  min-width: 0;
}
:deep(.fixed-input .el-input__wrapper) {
  position: relative;
  padding-right: 2rem !important;
  transition: none !important;
  box-sizing: border-box !important;
}
:deep(.fixed-input .el-input__clear) {
  position: absolute;
  right: 0.5rem;
  top: 50%;
  transform: translateY(-50%);
}

.icon-btn {
  --el-button-bg-color: transparent;
  --el-button-hover-bg-color: transparent;
  --el-button-active-bg-color: transparent;

  width: 2.1rem;
  height: 2.1rem;

  display: flex;
  justify-content: center;
  align-items: center;

  padding: 0;
  border-radius: 5px;
  transition: all 0.2s ease;
}
.icon-btn:hover {
  background-color: rgba(0, 0, 0, 0.05);
}
.icon-btn.danger:hover {
  background-color: rgba(255, 0, 0, 0.05);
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
  transition:
    all 0.25s ease-in-out,
    transform 0.15s ease,
    box-shadow 0.2s ease;
  cursor: pointer;
}
.manage-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.12);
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

  .form-col,
  .fixed-input {
    flex: 1 1 100%;
  }
}
</style>
