/*
 * Done by: Cheng Zhi Wen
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

public class Driver_TotalCase_popDensity_ratio {

    public static void main(String[] args) throws Exception {
        // TODO Auto-generated method stub
        Configuration conf = new Configuration();
        Job job = Job.getInstance(conf, "Driver");

        job.setJarByClass(Driver_TotalCase_popDensity_ratio.class);

        job.setMapperClass(TotalCase_popDensity_ratio_Mapper.class);
        job.setCombinerClass(TotalCase_popDensity_ratio_Reducer.class);
        job.setReducerClass(TotalCase_popDensity_ratio_Reducer.class);

        job.setOutputKeyClass(Text.class);
        job.setOutputValueClass(Text.class);

        Path inputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/new_2107_dataset_2.tsv");
        Path outputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/totalCase_populationDensity_ratio/" + new Date().getTime()); //use run-timeas output folder

        FileInputFormat.addInputPath(job, inputPath);
        FileOutputFormat.setOutputPath(job, outputPath);

        System.exit((job.waitForCompletion(true))?0:1);
    }

}

