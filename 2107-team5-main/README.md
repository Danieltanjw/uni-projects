# ICT2107 Team 5 - Big Data Analytics with Hadoop

## Project Overview

The ICT2107 Team 5 project is a comprehensive big data analytics solution built using Apache Hadoop ecosystem. This project demonstrates distributed computing capabilities for processing large datasets, implementing MapReduce algorithms, and visualizing results using advanced charting libraries. The system is designed to handle massive data processing tasks efficiently across distributed computing clusters.

## Features

### Core Capabilities
- **Distributed Data Processing**: Leverage Hadoop's distributed file system (HDFS) for scalable data storage
- **MapReduce Implementation**: Custom MapReduce jobs for parallel data processing
- **Data Visualization**: Interactive charts and graphs using JFreeChart library
- **Cluster Management**: Automated cluster setup and management scripts
- **Performance Monitoring**: Real-time monitoring of job execution and resource utilization
- **Fault Tolerance**: Built-in redundancy and error recovery mechanisms

### Big Data Processing
- **Large-scale Data Ingestion**: Efficient handling of massive datasets
- **Parallel Processing**: Distributed computation across multiple nodes
- **Data Transformation**: ETL (Extract, Transform, Load) operations
- **Aggregation and Analytics**: Statistical analysis and data summarization
- **Real-time Processing**: Stream processing capabilities for live data

## Technology Stack

### Big Data Technologies
- **Apache Hadoop 3.x**: Distributed storage and processing framework
- **HDFS (Hadoop Distributed File System)**: Scalable distributed storage
- **MapReduce**: Parallel processing programming model
- **YARN**: Resource management and job scheduling
- **Java 8+**: Primary programming language for MapReduce jobs

### Development Tools
- **Eclipse IDE**: Integrated development environment
- **Maven/Gradle**: Build automation and dependency management
- **JFreeChart**: Advanced charting and visualization library
- **Git**: Version control and collaborative development
- **JUnit**: Unit testing framework

### Infrastructure
- **Linux/Unix**: Operating system for Hadoop clusters
- **SSH**: Secure cluster communication
- **Docker**: Containerized deployment (optional)
- **Virtual Machines**: Development and testing environments

## Project Structure

```
2107-team5-main/
├── src/
│   ├── main/
│   │   ├── java/
│   │   │   ├── mapreduce/          # MapReduce job implementations
│   │   │   ├── utils/              # Utility classes and helpers
│   │   │   ├── visualization/      # Data visualization components
│   │   │   └── config/             # Configuration management
│   │   └── resources/
│   │       ├── hadoop-config/      # Hadoop configuration files
│   │       └── sample-data/        # Sample datasets for testing
│   └── test/
│       └── java/                   # Unit tests and integration tests
├── lib/
│   ├── jfreechart-x.x.x.jar      # JFreeChart library
│   ├── jcommon-x.x.x.jar          # JCommon dependency
│   └── hadoop-dependencies/        # Additional Hadoop libraries
├── scripts/
│   ├── setup-cluster.sh           # Cluster setup automation
│   ├── start-services.sh          # Service startup scripts
│   └── deploy-jobs.sh              # Job deployment automation
├── data/
│   ├── input/                      # Input datasets
│   ├── output/                     # Processing results
│   └── sample/                     # Sample data for testing
├── docs/
│   ├── architecture.md            # System architecture documentation
│   ├── user-guide.md              # User manual and tutorials
│   └── api-reference.md           # API documentation
├── group5.jar                      # Compiled project JAR file
├── input.txt                       # Sample input data
├── pom.xml                         # Maven configuration
└── README.md                       # Project documentation
```

## Getting Started

### Prerequisites

#### System Requirements
- **Java Development Kit (JDK) 8 or higher**
- **Apache Hadoop 3.x** (latest stable version recommended)
- **Eclipse IDE** (or IntelliJ IDEA)
- **Maven 3.6+** for dependency management
- **Linux/Unix environment** (Ubuntu 18.04+ recommended)
- **Minimum 8GB RAM** for development environment
- **SSH access** for cluster communication

#### Hardware Requirements
- **Development**: Single machine with 8GB+ RAM
- **Testing**: 3-node cluster (minimum 4GB RAM per node)
- **Production**: Multi-node cluster based on data volume

### Installation and Setup

#### 1. Hadoop Environment Setup

```bash
# Download and install Hadoop
wget https://downloads.apache.org/hadoop/common/hadoop-3.3.4/hadoop-3.3.4.tar.gz
tar -xzf hadoop-3.3.4.tar.gz
sudo mv hadoop-3.3.4 /opt/hadoop

# Set environment variables
echo 'export HADOOP_HOME=/opt/hadoop' >> ~/.bashrc
echo 'export HADOOP_CONF_DIR=$HADOOP_HOME/etc/hadoop' >> ~/.bashrc
echo 'export PATH=$PATH:$HADOOP_HOME/bin:$HADOOP_HOME/sbin' >> ~/.bashrc
source ~/.bashrc

# Configure Hadoop (edit core-site.xml, hdfs-site.xml, mapred-site.xml, yarn-site.xml)
```

#### 2. HDFS Setup and Initialization

```bash
# Format the namenode (ONLY run this once)
hdfs namenode -format

# Start HDFS services
start-dfs.sh

# Verify HDFS is running
hdfs dfsadmin -report

# Create input directory in HDFS
hdfs dfs -mkdir /input
hdfs dfs -mkdir /output

# Upload input data to HDFS
hdfs dfs -put input.txt /input/

# Verify data upload
hdfs dfs -ls /input
hdfs dfs -cat /input/input.txt
```

#### 3. YARN Setup (Resource Manager)

```bash
# Start YARN services
start-yarn.sh

# Verify YARN is running
yarn node -list
yarn application -list
```

### Project Compilation and Execution

#### 1. Compile the Project

```bash
# Using Maven
mvn clean compile package

# Or using Hadoop classpath
hadoop com.sun.tools.javac.Main *.java
jar cf group5.jar *.class
```

#### 2. Run MapReduce Jobs

```bash
# Execute the main MapReduce job
hadoop jar group5.jar input output

# For specific job classes
hadoop jar group5.jar com.team5.WordCountJob input output

# Monitor job progress
yarn application -list
yarn logs -applicationId <application_id>
```

#### 3. View Results

```bash
# List output files
hdfs dfs -ls /output

# View results
hdfs dfs -cat /output/part-r-00000

# Download results to local filesystem
hdfs dfs -get /output/part-r-00000 ./results.txt
```

### Development Environment Setup

#### Eclipse IDE Configuration

1. **Install Eclipse IDE for Java Developers**
2. **Configure Hadoop Libraries**:
   - Right-click project → Properties → Java Build Path → Libraries
   - Add External JARs → Navigate to `$HADOOP_HOME/share/hadoop/`
   - Add all JAR files from `common/`, `hdfs/`, `mapreduce/`, and `yarn/` directories

3. **Add JFreeChart Dependencies**:
   ```bash
   # Download JFreeChart
   wget https://github.com/jfree/jfreechart/releases/download/v1.5.3/jfreechart-1.5.3.jar
   wget https://github.com/jfree/jcommon/releases/download/v1.0.24/jcommon-1.0.24.jar
   ```
   - Add External JARs → Select `jfreechart-x.x.x.jar` and `jcommon-x.x.x.jar`

4. **Configure Build Path**:
   - Ensure all Hadoop and JFreeChart libraries are in the classpath
   - Set Java Build Path to use JDK 8 or higher

#### Git Integration in Eclipse

1. **Clone Repository**:
   - File → Import → Git → Projects from Git → Clone URI
   - Repository URL: `[your-repository-url]`
   - Enter credentials and select branch
   - Choose local destination directory
   - Select "Import existing Eclipse projects"

2. **Git Workflow**:
   ```bash
   # Clone repository
   git clone [repository-url]
   cd 2107-team5-main
   
   # Create feature branch
   git checkout -b feature/new-mapreduce-job
   
   # Make changes and commit
   git add .
   git commit -m "Add new MapReduce job for data analysis"
   
   # Push changes
   git push origin feature/new-mapreduce-job
   ```

## Key Components

### 1. MapReduce Jobs
- **Word Count**: Classic word frequency analysis
- **Data Aggregation**: Statistical summarization of large datasets
- **Log Analysis**: Processing and analyzing log files
- **Data Filtering**: Extracting relevant information from raw data
- **Join Operations**: Combining multiple datasets

### 2. Data Visualization
- **Bar Charts**: Frequency distributions and comparisons
- **Line Graphs**: Trend analysis over time
- **Pie Charts**: Proportional data representation
- **Histograms**: Statistical data distribution
- **Scatter Plots**: Correlation analysis

### 3. Performance Optimization
- **Combiner Functions**: Reduce network traffic
- **Partitioning**: Optimize data distribution
- **Compression**: Reduce storage and I/O overhead
- **Memory Management**: Efficient resource utilization
- **Parallel Processing**: Maximize cluster utilization

## Usage Examples

### Basic Word Count Example

```java
// Mapper class
public class WordCountMapper extends Mapper<LongWritable, Text, Text, IntWritable> {
    private final static IntWritable one = new IntWritable(1);
    private Text word = new Text();
    
    public void map(LongWritable key, Text value, Context context) 
            throws IOException, InterruptedException {
        String[] words = value.toString().toLowerCase().split("\\s+");
        for (String w : words) {
            word.set(w);
            context.write(word, one);
        }
    }
}

// Reducer class
public class WordCountReducer extends Reducer<Text, IntWritable, Text, IntWritable> {
    private IntWritable result = new IntWritable();
    
    public void reduce(Text key, Iterable<IntWritable> values, Context context)
            throws IOException, InterruptedException {
        int sum = 0;
        for (IntWritable val : values) {
            sum += val.get();
        }
        result.set(sum);
        context.write(key, result);
    }
}
```

### Data Visualization Example

```java
// Create chart from MapReduce results
public class ResultVisualizer {
    public static void createChart(String resultsPath) {
        DefaultCategoryDataset dataset = new DefaultCategoryDataset();
        
        // Read MapReduce output and populate dataset
        // ...
        
        JFreeChart chart = ChartFactory.createBarChart(
            "Word Frequency Analysis",
            "Words",
            "Frequency",
            dataset
        );
        
        // Display chart
        ChartFrame frame = new ChartFrame("Results", chart);
        frame.setVisible(true);
    }
}
```

## Performance Tuning

### Hadoop Configuration Optimization

```xml
<!-- mapred-site.xml -->
<configuration>
    <property>
        <name>mapreduce.map.memory.mb</name>
        <value>2048</value>
    </property>
    <property>
        <name>mapreduce.reduce.memory.mb</name>
        <value>4096</value>
    </property>
    <property>
        <name>mapreduce.map.java.opts</name>
        <value>-Xmx1638m</value>
    </property>
</configuration>
```

### Best Practices
- **Data Locality**: Process data where it's stored
- **Optimal Block Size**: Configure based on data characteristics
- **Combiner Usage**: Reduce network overhead
- **Compression**: Use appropriate compression codecs
- **Resource Allocation**: Balance memory and CPU usage

## Monitoring and Debugging

### Web Interfaces
- **NameNode UI**: `http://localhost:9870`
- **ResourceManager UI**: `http://localhost:8088`
- **JobHistory Server**: `http://localhost:19888`
- **DataNode UI**: `http://localhost:9864`

### Command Line Monitoring

```bash
# Check cluster health
hdfs dfsadmin -report
yarn node -list

# Monitor running jobs
yarn application -list
mapred job -list

# View job logs
yarn logs -applicationId <app_id>
hadoop job -logs <job_id>
```

## Troubleshooting

### Common Issues and Solutions

1. **NameNode Safe Mode**:
   ```bash
   hdfs dfsadmin -safemode leave
   ```

2. **Permission Denied**:
   ```bash
   hdfs dfs -chmod 755 /input
   hdfs dfs -chown $USER:$USER /input
   ```

3. **Out of Memory Errors**:
   - Increase heap size in mapred-site.xml
   - Optimize data structures in MapReduce code

4. **Slow Performance**:
   - Check data locality
   - Optimize block size
   - Use combiners
   - Enable compression

## Contributing

We welcome contributions to improve the project:

1. **Fork the Repository**
2. **Create Feature Branch**: `git checkout -b feature/new-algorithm`
3. **Implement Changes**: Add new MapReduce jobs or optimizations
4. **Add Tests**: Include unit tests and integration tests
5. **Update Documentation**: Document new features and APIs
6. **Submit Pull Request**: Describe changes and performance improvements

### Development Guidelines
- Follow Java coding standards and best practices
- Write comprehensive JavaDoc comments
- Include unit tests for all new functionality
- Optimize for performance and scalability
- Document configuration changes

## License

This project is developed as part of ICT2107 coursework. Please refer to your institution's academic policies regarding code sharing and usage.

## Acknowledgments

- **ICT2107 Course Team**: Academic guidance and support
- **Team 5 Members**: Collaborative development and testing
- **Apache Hadoop Community**: Open-source framework and documentation
- **JFreeChart Project**: Visualization library and examples
- **Big Data Community**: Best practices and optimization techniques

## Contact

For questions, suggestions, or collaboration opportunities, please contact the ICT2107 Team 5 development team through your course instructor or academic supervisor.

---

**Note**: This project demonstrates enterprise-level big data processing capabilities and serves as a foundation for scalable analytics solutions in production environments.
