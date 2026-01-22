<template>
  <div class="content-wrapper">
    <div class="header">
      <h2>Self Service Events</h2>
      <div>
        <button
          v-if="eventFilter.active"
          class="reset-btn"
          @click="resetEventFilter"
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
              :class="{ isFilled: eventFilter.active }"
            >
              filter_alt
            </span>
            <span v-if="!isMobile">Filter</span>
          </div>
        </el-button>
      </div>
    </div>

    <!-- Filter Modal -->
    <BaseModal
      :visible="showFilter"
      title="Events Filter"
      :width="'40%'"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @update:visible="showFilter = $event"
      @confirm="applyEventFilter"
    >
      <div class="modal-content-wrapper">
        <!-- Date Time Filter -->
        <el-date-picker
          v-if="!isMobile"
          v-model="eventFilterTemp.dateTimeRangeTemp"
          type="datetimerange"
          range-separator="To"
          start-placeholder="Start Date & Time"
          end-placeholder="End Date & Time"
          format="YYYY-MM-DD HH:mm"
          value-format="YYYY-MM-DD HH:mm"
          :shortcuts="dateTimeShortcuts"
          style="width: 100%; margin-bottom: 1rem"
        />

        <div v-else class="mobile-picker-block">
          <div style="width: 100%; display: flex; gap: 0.5rem">
            <el-date-picker
              v-model="mobileDateTime.startDate"
              type="date"
              placeholder="Start Date"
              value-format="YYYY-MM-DD"
              size="small"
              style="width: 50%"
            />
            <el-time-picker
              v-model="mobileDateTime.startTime"
              arrow-control
              placeholder="Start time"
              value-format="HH:mm"
              :default-value="new Date(2025, 9, 10, 0, 0)"
              size="small"
              style="width: 50%"
            />
          </div>
          <div style="width: 100%; display: flex; gap: 0.5rem">
            <el-date-picker
              v-model="mobileDateTime.endDate"
              type="date"
              placeholder="End Date"
              value-format="YYYY-MM-DD"
              size="small"
              style="width: 50%"
            />
            <el-time-picker
              v-model="mobileDateTime.endTime"
              arrow-control
              placeholder="End time"
              value-format="HH:mm"
              :default-value="new Date(2025, 9, 10, 0, 0)"
              size="small"
              style="width: 50%"
            />
          </div>
        </div>
        <!-- Search -->
        <el-input
          v-model="eventFilterTemp.searchKeywordTemp"
          placeholder="Search by keyword..."
          clearable
          style="width: 100%; margin-bottom: 1rem"
        />

        <!-- Service Type Filter -->
        <el-select
          v-model="eventFilterTemp.serviceTypeTemp"
          multiple
          clearable
          placeholder="Service Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in serviceTypeOptions"
            :key="item.value"
            :label="item.type_name"
            :value="item.type_name"
          />
        </el-select>

        <!-- Room Filter -->
        <el-select
          v-model="eventFilterTemp.roomTemp"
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
          v-model="eventFilterTemp.floorTemp"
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
          v-model="eventFilterTemp.status"
          multiple
          clearable
          placeholder="Event Status"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in eventStatusOptions"
            :key="item"
            :label="item"
            :value="item"
          />
        </el-select>
      </div>

      <template #footer>
        <el-button text @click="showFilter = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="applyEventFilter"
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
        <el-table-column prop="status" label="Status" width="180" sortable>
          <template #default="scope">
            <el-popconfirm
              v-if="scope.row.status === 'Pending'"
              title="Approve this event?"
              confirm-button-text="Approve"
              cancel-button-text="Cancel"
              width="300"
              :hide-after="50"
              @confirm="confirmApprove()"
              @cancel="notApprove()"
            >
              <!-- trigger -->
              <template #reference>
                <el-tag
                  :color="getStatusTagColor(scope.row.status)"
                  size="small"
                  style="
                    width: 6rem;
                    border-color: transparent;
                    cursor: pointer;
                    color: white;
                  "
                >
                  Pending
                </el-tag>
              </template>
              <template #actions="{ confirm, cancel }">
                <el-button size="small" text @click="cancel"
                  >Not Approve</el-button
                >
                <el-button
                  size="small"
                  color="var(--primary-color)"
                  @click="confirm"
                >
                  Approve
                </el-button>
              </template>
            </el-popconfirm>

            <!-- ถ้าไม่ใช่ Pending → แสดง tag ธรรมดา -->
            <el-tag
              v-else
              :color="getStatusTagColor(scope.row.status)"
              size="small"
              style="width: 6rem; border-color: transparent; color: white"
            >
              {{ scope.row.status }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="rack_name"
          label="Rack Name"
          width="200"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="room_name"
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
          prop="name"
          label="Client Name"
          min-width="150"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            {{ scope.row.name || 'N/A' }}
          </template>
        </el-table-column>
        <el-table-column
          prop="service_type"
          label="Service Type"
          min-width="150"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag
              :color="getServiceTypeTagColor(scope.row.service_type)"
              size="small"
              style="width: 8rem; border-color: transparent; color: white"
            >
              {{ scope.row.service_type }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="from_package"
          label="From Package"
          min-width="200"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="to_package"
          label="To Package"
          min-width="200"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="timestamp"
          label="Timestamp"
          width="200"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            {{ formatDateTime(scope.row.timestamp) }}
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
        :row-height="30"
        responsive
      >
        <template #item="{ item }">
          <el-popconfirm
            v-if="item.data.status === 'Pending'"
            title="Approve this event?"
            confirm-button-text="Approve"
            cancel-button-text="Cancel"
            width="300"
            :hide-after="50"
            @confirm="confirmApprove()"
            @cancel="notApprove()"
          >
            <!-- trigger -->
            <template #reference>
              <div class="event-card pending">
                <!-- Status -->
                <div class="row status-row">
                  <el-tag
                    :color="getStatusTagColor(item.data.status)"
                    size="small"
                    style="
                      border-color: transparent;
                      color: white;
                      min-width: 5rem;
                      text-align: center;
                    "
                  >
                    Pending
                  </el-tag>

                  <span class="timestamp">
                    {{ formatDateTime(item.data.timestamp) }}
                  </span>
                </div>

                <!-- Rack + Room -->
                <div class="row">
                  <div class="label">Rack:</div>
                  <div class="value">{{ item.data.rack_name }}</div>
                </div>

                <div class="row">
                  <div class="label">Room / Floor:</div>
                  <div class="value">
                    {{ item.data.room_name }} • {{ item.data.floor }}
                  </div>
                </div>

                <div class="row">
                  <div class="label">Client:</div>
                  <div class="value">{{ item.data.name }}</div>
                </div>

                <!-- Service Type -->
                <div class="row">
                  <el-tag
                    :color="getServiceTypeTagColor(item.data.service_type)"
                    size="small"
                    style="
                      width: 8rem;
                      border-color: transparent;
                      text-align: center;
                      color: white;
                    "
                  >
                    {{ item.data.service_type }}
                  </el-tag>
                </div>

                <div class="row">
                  <div class="label">From:</div>
                  <div class="value">{{ item.data.from_package }}</div>
                </div>

                <div class="row">
                  <div class="label">To:</div>
                  <div class="value">{{ item.data.to_package }}</div>
                </div>
              </div>
            </template>

            <template #actions="{ confirm, cancel }">
              <el-button size="small" text @click="cancel"
                >Not Approve</el-button
              >
              <el-button
                size="small"
                color="var(--primary-color)"
                @click="confirm"
              >
                Approve
              </el-button>
            </template>
          </el-popconfirm>

          <div v-else class="event-card">
            <!-- Status -->
            <div class="row status-row">
              <el-tag
                :color="getStatusTagColor(item.data.status)"
                size="small"
                style="
                  border-color: transparent;
                  color: white;
                  min-width: 5rem;
                  text-align: center;
                "
              >
                {{ item.data.status }}
              </el-tag>

              <span class="timestamp">
                {{ formatDateTime(item.data.timestamp) }}
              </span>
            </div>

            <!-- Rack + Room -->
            <div class="row">
              <div class="label">Rack:</div>
              <div class="value">{{ item.data.rack_name }}</div>
            </div>

            <div class="row">
              <div class="label">Room / Floor:</div>
              <div class="value">
                {{ item.data.room_name }} • {{ item.data.floor }}
              </div>
            </div>

            <!-- Client Name -->
            <div class="row">
              <div class="label">Client:</div>
              <div class="value">{{ item.data.name || 'N/A' }}</div>
            </div>

            <!-- Service Type -->
            <div class="row">
              <el-tag
                :color="getServiceTypeTagColor(item.data.service_type)"
                size="small"
                style="
                  width: 8rem;
                  border-color: transparent;
                  text-align: center;
                  color: white;
                "
              >
                {{ item.data.service_type }}
              </el-tag>
            </div>

            <!-- Packages -->
            <div class="row">
              <div class="label">From:</div>
              <div class="value">{{ item.data.from_package }}</div>
            </div>

            <div class="row">
              <div class="label">To:</div>
              <div class="value">{{ item.data.to_package }}</div>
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

import {
  startConnection,
  getSelfServiceConnection,
} from '../../services/signalr';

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
  ElDatePicker,
  ElTimePicker,
  ElPopconfirm,
} from 'element-plus';
import { mapActions } from 'pinia';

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
    ElDatePicker,
    ElTimePicker,
    BaseModal,
    BasePagination,
    ElPopconfirm,
    GridLayout,
  },
  data() {
    return {
      currentPage: 1,
      pageSize: 17,
      showFilter: false,
      eventFilterTemp: {
        searchKeywordTemp: '',
        serviceTypeTemp: [],
        roomTemp: [],
        floorTemp: [],
        dateTimeRangeTemp: null,
        status: [],
      },
      layout: [],
      dateTimeShortcuts: [
        {
          text: 'Last hour',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setHours(start.getHours() - 1);
            return [start, end];
          },
        },
        {
          text: 'Last day',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setDate(start.getDate() - 1);
            return [start, end];
          },
        },
        {
          text: 'Last week',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setDate(start.getDate() - 7);
            return [start, end];
          },
        },
        {
          text: 'Last month',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setMonth(start.getMonth() - 1);
            return [start, end];
          },
        },
      ],
      mobileDateTime: {
        startDate: null,
        startTime: null,
        endDate: null,
        endTime: null,
      },
      currentRowId: null,
      selectedEvent: null,
      showPop: false,
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useSelfServiceStore, [
      'filteredEventData',
      'eventFilter',
      'roomOptions',
      'floorOptions',
      'serviceTypeOptions',
      'eventStatusOptions',
    ]),
    totalItems() {
      return this.filteredEventData.length;
    },
    paginatedData() {
      const start = (this.currentPage - 1) * this.pageSize;
      const end = this.currentPage * this.pageSize;
      return this.filteredEventData.slice(start, end);
    },
  },
  watch: {
    filteredEventData() {
      this.currentPage = 1;
    },
    paginatedData: {
      immediate: true,
      flush: 'post',
      handler(newData) {
        let y = 0;
        this.layout = newData.map((row, index) => {
          const h = row.suggestion ? 8 : 6;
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
    'eventFilterTemp.dateTimeRangeTemp'(newVal) {
      if (newVal && newVal.length === 2) {
        const [start, end] = newVal;
        const [sDate, sTime] = start.split(' ');
        const [eDate, eTime] = end.split(' ');

        if (this.mobileDateTime.startDate !== sDate)
          this.mobileDateTime.startDate = sDate;
        if (this.mobileDateTime.startTime !== sTime)
          this.mobileDateTime.startTime = sTime;
        if (this.mobileDateTime.endDate !== eDate)
          this.mobileDateTime.endDate = eDate;
        if (this.mobileDateTime.endTime !== eTime)
          this.mobileDateTime.endTime = eTime;
      } else {
        if (this.mobileDateTime.startDate) this.mobileDateTime.startDate = null;
        if (this.mobileDateTime.startTime) this.mobileDateTime.startTime = null;
        if (this.mobileDateTime.endDate) this.mobileDateTime.endDate = null;
        if (this.mobileDateTime.endTime) this.mobileDateTime.endTime = null;
      }
    },
    mobileDateTime: {
      deep: true,
      handler(newVal) {
        const { startDate, startTime, endDate, endTime } = newVal;

        if (startDate && startTime && endDate && endTime) {
          const newRange = [
            `${startDate} ${startTime}`,
            `${endDate} ${endTime}`,
          ];
          const current = this.eventFilterTemp.dateTimeRangeTemp;

          if (
            !current ||
            current[0] !== newRange[0] ||
            current[1] !== newRange[1]
          ) {
            this.eventFilterTemp.dateTimeRangeTemp = newRange;
          }
        } else {
          if (this.eventFilterTemp.dateTimeRangeTemp !== null) {
            this.eventFilterTemp.dateTimeRangeTemp = null;
          }
        }
      },
    },
  },
  async mounted() {
    this.preloadSelfServiceEventData();
    this.resetFilters('event');

    const conn = getSelfServiceConnection();

    conn.off('NewEvents');
    conn.off('StatusUpdated');
    // New event
    conn.on('NewEvents', (dto) => {
      this.addNewEvent(dto);
    });

    conn.on('StatusUpdated', () => {
      this.fetchEvents();
    });

    await startConnection();
  },
  methods: {
    ...mapActions(useSelfServiceStore, [
      'preloadSelfServiceEventData',
      'applyFilters',
      'resetFilters',
      'getServiceTypeTagColor',
      'getStatusTagColor',
      'approveEvent',
      'addNewEvent',
      'fetchEvents',
    ]),
    formatDateTime,
    openFilterModal() {
      this.eventFilterTemp.searchKeywordTemp = this.eventFilter.searchKeyword;
      this.eventFilterTemp.serviceTypeTemp = [...this.eventFilter.serviceType];
      this.eventFilterTemp.roomTemp = [...this.eventFilter.room];
      this.eventFilterTemp.floorTemp = [...this.eventFilter.floor];
      this.eventFilterTemp.dateTimeRangeTemp = this.eventFilter.dateTimeRange
        ? [...this.eventFilter.dateTimeRange]
        : null;
      this.eventFilterTemp.status = this.eventFilter.status;

      this.showFilter = true;
    },
    applyEventFilter() {
      this.applyFilters(this.eventFilterTemp, 'event');

      this.showFilter = false;
    },
    resetEventFilter() {
      this.resetFilters('event');

      this.eventFilterTemp.searchKeywordTemp = '';
      this.eventFilterTemp.serviceTypeTemp = [];
      this.eventFilterTemp.roomTemp = [];
      this.eventFilterTemp.floorTemp = [];
      this.eventFilterTemp.dateTimeRangeTemp = null;
      this.eventFilterTemp.status = [];

      if (!this.isMobile) this.$refs.tableRef.clearFilter();
    },
    getRowClass({ row }) {
      let cls = '';

      if (row.id === this.currentRowId) {
        cls += ' is-selected';
      }

      // if (this.realtimeQueue.includes(row.id)) {
      //   cls += ' row-flash';
      // }

      return cls;
    },
    async handleRowClick(row) {
      if (row.status === 'Pending') {
        this.selectedEvent = row;
      }
    },
    async confirmApprove() {
      if (!this.selectedEvent) return;

      await this.approveEvent(this.selectedEvent.id, true);

      this.selectedEvent = null;
    },
    async notApprove() {
      if (!this.selectedEvent) return;

      await this.approveEvent(this.selectedEvent.id, false);

      this.selectedEvent = null;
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

.mobile-picker-block {
  display: flex;
  flex-wrap: wrap;
  justify-content: first baseline;
  gap: 0.5rem;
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

  :deep(.el-picker-panel) {
    width: 100vw !important;
    left: 0 !important;
    right: 0 !important;
    border-radius: 0 !important;
    max-width: 100% !important;
  }

  :deep(.el-date-range-picker__content) {
    flex-direction: column !important;
    gap: 1rem;
  }

  :deep(.el-date-range-picker__time-header) {
    flex-direction: column !important;
    gap: 0.5rem;
  }

  .event-card {
    width: 100%;
    background: white;
    border-radius: 6px;
    padding: 0.8rem;
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
    display: flex;
    flex-direction: column;
    gap: 0.4rem;
    font-size: 0.9rem;
  }

  .event-card .row {
    display: flex;
    justify-content: space-between;
  }

  .event-card .label {
    font-weight: 600;
    color: #555;
  }

  .event-card .value {
    text-align: right;
    color: #333;
  }

  .event-card .timestamp {
    font-size: 0.8rem;
    color: #777;
  }
}
</style>
