<template>
  <div class="contain-wrapper">
    <div class="header">
      <h2>Sensors Events</h2>
      <div>
        <el-button
          v-if="isFilter"
          text
          type="info"
          style="text-decoration: underline"
          @click="resetFilter"
        >
          Reset
        </el-button>
        <el-button
          class="filter-btn"
          color="var(--primary-color)"
          @click="showFilterModal"
        >
          <div class="filter-btn-content">
            <span
              class="material-symbols-rounded"
              :class="{ isFilled: isFilter }"
            >
              filter_alt
            </span>
            <span v-if="!isMobile">Filter</span>
          </div>
        </el-button>
      </div>
    </div>

    <div class="content">
      <el-table
        v-if="!isMobile"
        :data="paginatedData"
        style="width: 100%"
        stripe
      >
        <el-table-column prop="eventName" label="Event Name" min-width="180" />
        <el-table-column prop="eventType" label="Event Type" width="120">
          <template #default="scope">
            <el-tag :type="getTagType(scope.row.eventType)">
              {{ scope.row.eventType }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="sensorName"
          label="Sensor Name"
          min-width="150"
        />
        <el-table-column prop="details" label="Details" min-width="250" />
        <el-table-column prop="timestamp" label="Timestamp" width="200" />
      </el-table>

      <div class="pagination-wrapper">
        <el-pagination
          v-model:current-page="currentPage"
          :page-size="pageSize"
          layout="prev, pager, next"
          :total="totalItems"
          background
        />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'pinia';
import { useUiStore } from '../../store/ui';

import {
  ElTable,
  ElTableColumn,
  ElTag,
  ElPagination,
  ElButton,
} from 'element-plus';

export default {
  name: 'SensorEventsPage',
  components: {
    ElTable,
    ElTableColumn,
    ElTag,
    ElPagination,
    ElButton,
  },
  data() {
    return {
      isFilter: false,
      currentPage: 1,
      pageSize: 10,
      tableData: [
        {
          eventName: 'High Temperature Alert',
          eventType: 'Critical',
          sensorName: 'TempSensor-R01-A',
          details: 'Temperature reached 45.2°C',
          timestamp: '2025-10-22 14:10:15',
        },
        {
          eventName: 'Server Rebooted',
          eventType: 'Info',
          sensorName: 'SystemMonitor-S05',
          details: 'Server #5 was rebooted successfully',
          timestamp: '2025-10-22 13:55:02',
        },
        {
          eventName: 'CPU Load Critical',
          eventType: 'Critical',
          sensorName: 'CPUMonitor-S05',
          details: 'CPU load at 98% for 5 minutes',
          timestamp: '2025-10-22 13:45:33',
        },
        {
          eventName: 'Disk Space Low',
          eventType: 'Warning',
          sensorName: 'DiskHealth-S02',
          details: 'Disk /dev/sda1 is 92% full',
          timestamp: '2025-10-22 13:30:18',
        },
        {
          eventName: 'Network Latency High',
          eventType: 'Warning',
          sensorName: 'NetPing-R01-A',
          details: 'Ping to gateway > 150ms',
          timestamp: '2025-10-22 13:21:44',
        },
        {
          eventName: 'User Login Failed',
          eventType: 'Info',
          sensorName: 'AuthLogger-S01',
          details: "Failed login attempt for user 'admin'",
          timestamp: '2025-10-22 13:15:09',
        },
        {
          eventName: 'Cooling System Offline',
          eventType: 'Critical',
          sensorName: 'HVAC-Main-Control',
          details: 'Main cooling unit stopped responding',
          timestamp: '2025-10-22 12:50:57',
        },
        {
          eventName: 'Power Fluctuation',
          eventType: 'Warning',
          sensorName: 'PDU-R01-A',
          details: 'Voltage dropped to 210V',
          timestamp: '2025-10-22 12:40:21',
        },
        {
          eventName: 'Backup Job Started',
          eventType: 'Info',
          sensorName: 'BackupDaemon-S09',
          details: 'Daily backup process has started',
          timestamp: '2025-10-22 12:30:00',
        },
        {
          eventName: 'Firewall Rule Update',
          eventType: 'Info',
          sensorName: 'Firewall-GW-01',
          details: "Rule #2045 was updated by 'sysadmin'",
          timestamp: '2025-10-22 12:15:11',
        },
        {
          eventName: 'High Humidity Alert',
          eventType: 'Warning',
          sensorName: 'Humidity-R01-A',
          details: 'Humidity reached 75% RH',
          timestamp: '2025-10-22 12:05:48',
        },
        // 🆕 mock ข้อมูลเพิ่มเติม
        {
          eventName: 'UPS Battery Low',
          eventType: 'Critical',
          sensorName: 'UPS-Main-01',
          details: 'Battery charge below 15%',
          timestamp: '2025-10-22 11:58:32',
        },
        {
          eventName: 'New Device Connected',
          eventType: 'Info',
          sensorName: 'Switch-R02-B',
          details: 'Device with MAC 00:1A:C2:7B:00:47 connected to port 12',
          timestamp: '2025-10-22 11:50:11',
        },
        {
          eventName: 'Database Connection Lost',
          eventType: 'Critical',
          sensorName: 'DBServer-SQL-01',
          details: 'Lost connection to database cluster node #2',
          timestamp: '2025-10-22 11:40:27',
        },
        {
          eventName: 'Temperature Normalized',
          eventType: 'Info',
          sensorName: 'TempSensor-R01-A',
          details: 'Temperature returned to 32.1°C',
          timestamp: '2025-10-22 11:35:44',
        },
        {
          eventName: 'Access Granted',
          eventType: 'Info',
          sensorName: 'AuthLogger-S01',
          details: "User 'engineer01' logged in successfully",
          timestamp: '2025-10-22 11:25:19',
        },
        {
          eventName: 'Fan Speed Reduced',
          eventType: 'Warning',
          sensorName: 'HVAC-Main-Control',
          details: 'Cooling fan speed reduced to 60%',
          timestamp: '2025-10-22 11:15:03',
        },
        {
          eventName: 'Network Interface Down',
          eventType: 'Critical',
          sensorName: 'Router-GW-02',
          details: 'Interface eth1 is down',
          timestamp: '2025-10-22 11:00:10',
        },
        {
          eventName: 'Maintenance Mode Activated',
          eventType: 'Info',
          sensorName: 'SystemMonitor-S05',
          details: 'Server entered maintenance mode',
          timestamp: '2025-10-22 10:50:00',
        },
        {
          eventName: 'Firmware Update Available',
          eventType: 'Info',
          sensorName: 'Firewall-GW-01',
          details: 'New firmware v2.3.4 ready to install',
          timestamp: '2025-10-22 10:40:00',
        },
      ],
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    totalItems() {
      return this.tableData.length;
    },
    paginatedData() {
      const start = (this.currentPage - 1) * this.pageSize;
      const end = this.currentPage * this.pageSize;
      return this.tableData.slice(start, end);
    },
  },
  methods: {
    showFilterModal() {
      this.isFilter = true;
    },
    resetFilter() {
      this.isFilter = false;
    },
    getTagType(eventType) {
      if (eventType === 'Critical') return 'danger';
      if (eventType === 'Warning') return 'warning';
      return 'info';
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
  margin-bottom: 1rem;
}

.header h2 {
  color: var(--primary-color);
  font-size: clamp(1.4rem, 2vw, 1.8rem);
}

.filter-btn {
  border-radius: 5px !important;
  padding: clamp(1rem, 2vw, 1.1rem) clamp(0.8rem, 2vw, 1rem) !important;
}

.filter-btn-content {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.filter-btn .material-symbols-rounded {
  font-variation-settings:
    'FILL' 0,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
  font-size: 1.5rem;
  color: var(--septenary-color);
}

.filter-btn .material-symbols-rounded.isFilled {
  font-variation-settings:
    'FILL' 1,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
}

.filter-btn span {
  font-size: 1rem;
  font-weight: 600;
}

.pagination-wrapper {
  display: flex;
  justify-content: flex-end;
  margin-top: 1rem;
}
</style>
