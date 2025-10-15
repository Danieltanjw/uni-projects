/*
 * Done by: Zac Tan
 */
package data_visualisation;

import java.io.IOException;
import java.util.Date;

import org.apache.hadoop.conf.Configuration;
import org.apache.hadoop.fs.Path;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.io.Text;

import org.apache.hadoop.mapreduce.Job;
import org.apache.hadoop.mapreduce.lib.input.FileInputFormat;
import org.apache.hadoop.mapreduce.lib.output.FileOutputFormat;

public class Driver_average_vaccination_ratio_new_cases {

    public static void main(String[] args) throws Exception {
        // TODO Auto-generated method stub
        Configuration conf = new Configuration();
        Job job = Job.getInstance(conf, "Driver");

        job.setJarByClass(Driver_average_vaccination_ratio_new_cases.class);

        job.setMapperClass(average_vaccination_ratio_new_cases_Mapper.class);
        job.setCombinerClass(average_vaccination_ratio_new_cases_Reducer.class);
        job.setReducerClass(average_vaccination_ratio_new_cases_Reducer.class);

        job.setOutputKeyClass(Text.class);
        job.setOutputValueClass(Text.class);

        Path inputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/new_2107_dataset_2.tsv");
        Path outputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/average_vaccination_ratio_new_cases/" + new Date().getTime()); //use run-timeas output folder

        FileInputFormat.addInputPath(job, inputPath);
        FileOutputFormat.setOutputPath(job, outputPath);

        System.exit((job.waitForCompletion(true))?0:1);
    }

}