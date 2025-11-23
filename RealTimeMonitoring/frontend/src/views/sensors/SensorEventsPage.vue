<template>
  <div class="content-wrapper">
    <div class="header">
      <h2>Sensors Events</h2>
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
        <!-- Search -->
        <el-input
          v-model="eventFilterTemp.searchKeywordTemp"
          placeholder="Search by keyword..."
          clearable
          style="width: 100%; margin-bottom: 1rem"
        />

        <!-- Event Type Filter -->
        <el-select
          v-model="eventFilterTemp.eventTypeTemp"
          multiple
          clearable
          placeholder="Event Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in eventTypeOptions"
            :key="item"
            :label="item"
            :value="item"
          />
        </el-select>

        <!-- Equipment Type Filter -->
        <el-select
          v-model="eventFilterTemp.equipmentTypeTemp"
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

        <!-- Sensor Type Filter -->
        <el-select
          v-model="eventFilterTemp.sensorTypeTemp"
          multiple
          clearable
          placeholder="Sensor Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in sensorTypeOptions"
            :key="item.id"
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
      </div>

      <template #footer>
        <el-button text @click="showFilter = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="applyEventFilter"
          >Apply</el-button
        >
      </template>
    </BaseModal>

    <!-- Anomaly Modal -->
    <BaseModal
      :visible="showAnomalyModal"
      title="Anomaly Event"
      :width="'60%'"
      :fullscreen="isMobile"
      :align-center="true"
      :show-close="true"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @close="() => (showAnomalyModal = false)"
    >
      <div class="anomaly-modal-wrapper">
        <!-- Event details -->
        <div class="event-detail">
          <p><b>Event Type:</b> {{ selectedEvent?.eventType }}</p>
          <p>
            <b>Room:</b> {{ selectedEvent?.room }} (Floor
            {{ selectedEvent?.floor }})
          </p>
          <p><b>Equipment:</b> {{ selectedEvent?.equipmentName }}</p>
          <p><b>Sensor:</b> {{ selectedEvent?.sensorName }}</p>
          <p>
            <b>Timestamp:</b> {{ formatDateTime(selectedEvent?.timestamp) }}
          </p>
          <p v-if="selectedEvent?.suggestion">
            <b>Suggestion:</b> {{ selectedEvent.suggestion }}
          </p>
        </div>

        <!-- CUSUM chart -->
        <v-chart
          v-if="cusumOption"
          class="cusum-chart"
          :option="cusumOption"
          autoresize
        />
      </div>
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
          prop="eventType"
          label="Event Type"
          width="130"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag
              :type="getEventType(scope.row.eventType)"
              style="width: 5rem"
            >
              {{ scope.row.eventType }}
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
          prop="equipmentName"
          label="Eqpt. Name"
          min-width="150"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="equipmentType"
          label="Eqpt. Type"
          min-width="100"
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
          prop="sensorName"
          label="Sensor Name"
          min-width="150"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="sensorType"
          label="Sensor Type"
          min-width="100"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag style="width: 5rem">
              {{ scope.row.sensorType }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="suggestion"
          label="Suggestion"
          min-width="250"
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
        :row-height="20"
        responsive
      >
        <template #item="{ item }">
          <div class="event-card" @click="handleRowClick(item.data)">
            <div>
              <el-tag
                :type="getEventType(item.data.eventType)"
                style="width: 25%"
              >
                {{ item.data.eventType }}
              </el-tag>
              <span>{{ item.data.timestamp }}</span>
            </div>

            <div>
              <el-tag style="width: 25%">
                {{ item.data.equipmentType }}
              </el-tag>
              <span>{{ item.data.equipmentName }}</span>
            </div>

            <div>
              <el-tag style="width: 25%">
                {{ item.data.sensorType }}
              </el-tag>
              <span>{{ item.data.sensorName }}</span>
            </div>

            <div v-if="item.data.suggestion" class="suggestion-box">
              <p>💡 {{ item.data.suggestion }}</p>
              <span> more... </span>
            </div>

            <div class="room">
              <el-tag type="info" effect="plain" round>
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
import { formatDateTime } from '../../utils/dateFormat';
import api from '../../api/axios';
import { mapState } from 'pinia';
import { useUiStore } from '../../store/ui';
import { useSensorStore } from '../../store/sensor';

import VChart from 'vue-echarts';
import { GridLayout } from 'grid-layout-plus';

import BaseModal from '../../components/molecules/BaseModal.vue';
import BasePagination from '../../components/molecules/BasePagination.vue';

import { ElTable, ElTableColumn, ElTag, ElButton } from 'element-plus';
import { mapActions } from 'pinia';
import { ElSelect } from 'element-plus';
import { ElOption } from 'element-plus';
import { ElInput } from 'element-plus';
import { ElDatePicker } from 'element-plus';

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
    BaseModal,
    BasePagination,
    GridLayout,
    VChart,
  },
  data() {
    return {
      currentPage: 1,
      pageSize: 17,
      showFilter: false,
      eventFilterTemp: {
        searchKeywordTemp: '',
        eventTypeTemp: [],
        equipmentTypeTemp: [],
        sensorTypeTemp: [],
        roomTemp: [],
        floorTemp: [],
        dateTimeRangeTemp: null,
      },
      layout: [],
      eventTypeOptions: [
        'Anomaly',
        'Critical High',
        'Critical Low',
        'Lost',
        'Normal',
      ],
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
      currentRowId: null,
      showAnomalyModal: false,
      selectedEvent: null,
      cusumSeries: [],
      cusumOption: null,
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useSensorStore, [
      'filteredEventData',
      'eventFilter',
      'roomOptions',
      'floorOptions',
      'equipmentTypeOptions',
      'sensorTypeOptions',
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
  },
  async mounted() {
    this.preloadSensorEventData();
    this.resetFilters('event');
  },
  methods: {
    ...mapActions(useSensorStore, [
      'preloadSensorEventData',
      'applyFilters',
      'resetFilters',
    ]),
    formatDateTime,
    openFilterModal() {
      this.eventFilterTemp.searchKeywordTemp = this.eventFilter.searchKeyword;
      this.eventFilterTemp.eventTypeTemp = [...this.eventFilter.eventType];
      this.eventFilterTemp.equipmentTypeTemp = [
        ...this.eventFilter.equipmentType,
      ];
      this.eventFilterTemp.sensorTypeTemp = [...this.eventFilter.sensorType];
      this.eventFilterTemp.roomTemp = [...this.eventFilter.room];
      this.eventFilterTemp.floorTemp = [...this.eventFilter.floor];
      this.eventFilterTemp.dateTimeRangeTemp = this.eventFilter.dateTimeRange
        ? [...this.eventFilter.dateTimeRange]
        : null;

      this.showFilter = true;
    },
    applyEventFilter() {
      this.applyFilters(this.eventFilterTemp, 'event');

      this.showFilter = false;
    },
    resetEventFilter() {
      this.resetFilters('event');

      this.eventFilterTemp.searchKeywordTemp = '';
      this.eventFilterTemp.eventTypeTemp = [];
      this.eventFilterTemp.equipmentTypeTemp = [];
      this.eventFilterTemp.sensorTypeTemp = [];
      this.eventFilterTemp.roomTemp = [];
      this.eventFilterTemp.floorTemp = [];
      this.eventFilterTemp.dateTimeRangeTemp = null;

      if (!this.isMobile) this.$refs.tableRef.clearFilter();
    },
    getEventType(eventType) {
      switch (eventType) {
        case 'Critical High':
        case 'Critical Low':
          return 'warning';
        case 'Anomaly':
          return 'danger';
        case 'Lost':
          return 'info';
        default:
          return 'primary';
      }
    },
    getRowClass({ row }) {
      return row.id === this.currentRowId ? 'is-selected' : '';
    },
    async handleRowClick(row) {
      this.currentRowId = row.id;

      if (row.eventType === 'Anomaly') {
        this.selectedEvent = row;
        this.showAnomalyModal = true;

        await this.loadCusumData(row.id);
        this.buildCusumChart();
      }
    },
    async loadCusumData(eventId) {
      const res = await api.get(`/api/events/${eventId}/cusum`);

      // รองรับหลายรูปแบบ response
      const data = res.data?.data || res.data;

      this.cusumSeries = Array.isArray(data) ? data : [];
    },
    buildCusumChart() {
      if (!Array.isArray(this.cusumSeries) || this.cusumSeries.length === 0) {
        this.cusumOption = null;
        return;
      }

      const x = this.cusumSeries.map((d) => d.timestamp);

      const mean = this.cusumSeries.map((d) => d.baseline_mean);

      this.cusumOption = {
        tooltip: { trigger: 'axis' },
        legend: { data: ['Value', 'Baseline Mean', 'UC', 'LC', 'UCL', 'LCL'] },
        grid: { left: '3%', right: '3%', bottom: '3%', containLabel: true },

        xAxis: { type: 'category', data: x },
        yAxis: { type: 'value', scale: true },

        series: [
          {
            name: 'Value',
            type: 'line',
            data: this.cusumSeries.map((d) => d.value),
            smooth: true,
          },
          {
            name: 'Baseline Mean',
            type: 'line',
            data: mean,
            smooth: true,
            lineStyle: { type: 'dashed' },
          },
          {
            name: 'UC',
            type: 'line',
            data: this.cusumSeries.map((d) => d.uc),
            smooth: true,
          },
          {
            name: 'LC',
            type: 'line',
            data: this.cusumSeries.map((d) => d.lc),
            smooth: true,
          },
          {
            name: 'UCL',
            type: 'line',
            data: this.cusumSeries.map((d) => d.ucl),
            lineStyle: { type: 'dashed' },
          },
          {
            name: 'LCL',
            type: 'line',
            data: this.cusumSeries.map((d) => d.lcl),
            lineStyle: { type: 'dashed' },
          },
        ],
      };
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
:deep(.el-table__body tr.is-selected > td) {
  background-color: #e6f0ff !important;
  transition: background-color 0.25s ease;
}

.anomaly-modal-wrapper {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.event-detail {
  background: #f5f8ff;
  padding: 0.8rem;
  border-radius: 8px;
  font-size: 0.95rem;
}

.cusum-chart {
  width: 100%;
  height: 400px;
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
    height: 100%;
    background: white;
    border-radius: 5px;
    box-shadow: 0 2px 10px rgba(0, 0, 0, 0.08);
    padding: 0.7rem;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    font-size: 0.9rem;
  }

  .event-card div:nth-child(1) {
    display: flex;
    justify-content: space-between;
  }
  .event-card div:nth-child(2) {
    display: flex;
    gap: 1rem;
  }
  .event-card div:nth-child(3) {
    display: flex;
    gap: 1rem;
  }
  .event-card .room {
    display: flex;
    justify-content: flex-end;
    gap: 0.3rem;
  }

  .suggestion-box {
    font-size: 0.8rem;
    color: black;
    background-color: #fff5d2;
    border-radius: 5px;
    padding: 0.2rem 0.5rem;
  }

  .suggestion-box p {
    display: block;
    mask-image: linear-gradient(to bottom, white, transparent);
    height: 3rem;
  }

  .suggestion-box span {
    display: flex;
    justify-self: end;
    font-weight: 500;
  }
}
</style>
