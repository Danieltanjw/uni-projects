/*
 * Done by: Brandon Neo
 */
package data_visualisation;

import java.net.URI;
import java.util.Date;

import org.apache.hadoop.io.Text;
import org.apache.hadoop.conf.Configuration;
import org.apache.hadoop.fs.Path;
import org.apache.hadoop.mapreduce.Job;
import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.io.LongWritable;
import org.apache.hadoop.mapreduce.lib.chain.ChainMapper;
import org.apache.hadoop.mapreduce.lib.input.FileInputFormat;
import org.apache.hadoop.mapreduce.lib.output.FileOutputFormat;




public class DriverCase {
    public static void main(String[] args) throws Exception {
        Configuration conf = new Configuration();
        Job job = Job.getInstance(conf, "Driver");
        job.setJarByClass(DriverCase.class);
        Path inPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/country.csv");
        Path outPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/output/" + new Date().getTime());
        outPath.getFileSystem(conf).delete(outPath, true);

        //Put this file to distributed cache so we can use it to join
        job.addCacheFile(new URI("hdfs://localhost:9000/user/phamvanvung/covid/continent_full.tsv"));

        Configuration validationConf = new Configuration(false);
        ChainMapper.addMapper(job, ValidMapper.class, LongWritable.class, Text.class, LongWritable.class, Text.class, validationConf);

        Configuration ansConf = new Configuration(false);
        ChainMapper.addMapper(job, CaseMapper.class, LongWritable.class, Text.class, Text.class, IntWritable.class, ansConf);

        job.setMapperClass(ChainMapper.class);

        job.setCombinerClass(CaseReduce.class);
        job.setReducerClass(CaseReduce.class);
        System.out.println("Driver Test for total case");
        job.setOutputKeyClass(Text.class);
        job.setOutputValueClass(IntWritable.class);
        FileInputFormat.addInputPath(job, inPath);
        FileOutputFormat.setOutputPath(job, outPath);
        System.exit(job.waitForCompletion(true) ? 0: 1);
       
    }
}
